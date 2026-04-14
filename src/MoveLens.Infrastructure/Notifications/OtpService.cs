using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MoveLens.Application.Common.Errors;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Application.Common.Settings;
using MoveLens.Domain.Common.Results;
using MoveLens.Infrastructure.Identity;
using System.Security.Cryptography;

namespace MoveLens.Infrastructure.Services;

public sealed class OtpService(
    UserManager<AppUser> userManager,
    IEmailService emailService,
     IEmailTempService templateService,
    IOptions<OtpSettings> options,
    ILogger<OtpService> logger)
    : IOtpService
{
    private readonly OtpSettings _settings = options.Value;

    
    public async Task<Result<Success>> SendEmailConfirmationAsync(
        string email, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null) return Result.Success;

        if (user.EmailConfirmed)
            return ApplicationErrors.Otp.AlreadyVerified;

        var otp = GenerateOtp();
        var htmlbody = templateService.GetOtpTemplate(otp);

        await userManager.SetAuthenticationTokenAsync(user, "Email", "EmailConfirmation", otp);

        var sent = await emailService.SendAsync(
            to: email,
            subject: "MoveLens — تأكيد البريد الإلكتروني",
            htmlBody: htmlbody,
            ct: ct);

        if (!sent)
        {
            logger.LogError("Failed to send confirmation OTP to {Email}", email);
            return ApplicationErrors.Otp.SendFailed;
        }

        logger.LogInformation("Confirmation OTP sent to {Email}", email);
        return Result.Success;
    }

    public async Task<Result<Success>> VerifyEmailConfirmationAsync(
        string email, string otp, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null) return ApplicationErrors.Otp.Invalid;

        if (user.EmailConfirmed) return ApplicationErrors.Otp.AlreadyVerified;

        var stored = await userManager.GetAuthenticationTokenAsync(
            user, "Email", "EmailConfirmation");

        if (stored is null || stored != otp)
            return ApplicationErrors.Otp.Invalid;

        user.EmailConfirmed = true;
        await userManager.UpdateAsync(user);
        await userManager.RemoveAuthenticationTokenAsync(user, "Email", "EmailConfirmation");

        logger.LogInformation("Email confirmed: {Email}", email);
        return Result.Success;
    }

    public async Task<bool> IsEmailConfirmedAsync(string email, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        return user?.EmailConfirmed ?? false;
    }

    public async Task<Result<Success>> SendPasswordResetAsync(
        string email, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null || !user.EmailConfirmed)
            return Result.Success; // لا نكشف

        var otp = GenerateOtp();
        var htmlbody = templateService.GetOtpTemplate(otp);

        await userManager.SetAuthenticationTokenAsync(user, "Email", "PasswordReset", otp);

        var sent = await emailService.SendAsync(
            to: email,
            subject: "MoveLens — إعادة تعيين كلمة المرور",
            htmlBody: htmlbody,
            ct: ct);

        if (!sent)
        {
            logger.LogError("Failed to send reset OTP to {Email}", email);
            return ApplicationErrors.Otp.SendFailed;
        }

        logger.LogInformation("Reset OTP sent to {Email}", email);
        return Result.Success;
    }

    public async Task<Result<Success>> VerifyAndResetPasswordAsync(
        string email, string otp, string newPassword, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null) return ApplicationErrors.Otp.Invalid;

        var stored = await userManager.GetAuthenticationTokenAsync(
            user, "Email", "PasswordReset");

        if (stored is null || stored != otp)
            return ApplicationErrors.Otp.Invalid;

        var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, resetToken, newPassword);

        if (!result.Succeeded)
        {
            var err = result.Errors.First();
            return Error.Validation(err.Code, err.Description);
        }

        await userManager.RemoveAuthenticationTokenAsync(user, "Email", "PasswordReset");

        logger.LogInformation("Password reset for {Email}", email);
        return Result.Success;
    }

    private string GenerateOtp()  
    {
        var bytes = new byte[4];
        RandomNumberGenerator.Fill(bytes);
        var number = BitConverter.ToUInt32(bytes, 0) % (uint)Math.Pow(10, _settings.OtpLength);
        return number.ToString($"D{_settings.OtpLength}");
    }

}