using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Auth;
using MoveLens.Application.Features.Identity;
using MoveLens.Application.Features.Identity.Commands.ForgotPassword;
using MoveLens.Application.Features.Identity.Commands.ResendOtp;
using MoveLens.Application.Features.Identity.Commands.ResetPassword;
using MoveLens.Application.Features.Identity.Commands.SocialLogin;
using MoveLens.Application.Features.Identity.Commands.VerifyOtp;
using MoveLens.Application.Features.Identity.Queries.RefreshToken;
using MoveLens.Application.Features.Identity.Queries.RefreshTokens;
using MoveLens.Application.Features.Users.Commands.Register;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Application.Features.Users.Queries.Login;

namespace MoveLens.API.Controllers.Public;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController(ISender sender) : ControllerBase
{

    [HttpPost("signup")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> SignUp(
        [FromBody] SignUpRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new RegisterUserCommand(
                request.FullName,
                request.Email,
                request.Password,
                request.ConfirmPassword,
                request.DeviceToken), ct);

        return result.ToActionResult(value =>
            StatusCode(201, ApiResponse<RegisterUserResponse>.SuccessResponse(
                value,
                "User registered successfully. Please check your email for the OTP.")));
    }


    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new LoginQuery(request.Email, request.Password,request.DeviceToken), ct);

        return result.ToActionResult(response =>
            Ok(ApiResponse<LoginResponse>.SuccessResponse(
                response, "Login successful.")));
    }


    [HttpPost("verify-otp")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> VerifyOtp(
        [FromBody] VerifyOtpRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new VerifyOtpCommand(request.Email, request.Otp), ct);

        return result.ToActionResult(_ =>
            Ok(ApiResponse<object>.SuccessResponse(
                new { verified = true },
                "Email verified successfully. You can now log in.")));
    }



    [HttpPost("resend-otp")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResendOtp(
        [FromBody] ResendOtpRequest request, CancellationToken ct)
    {
        var result= await sender.Send(new ResendOtpCommand(request.Email), ct);

        return result.ToActionResult(_ =>
     Ok(ApiResponse<object>.SuccessResponse(new { }, "New OTP sent.")));
    }


    [HttpPost("forgot-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordRequest request, CancellationToken ct)
    {
        await sender.Send(new ForgotPasswordCommand(request.Email), ct);

        return Ok(ApiResponse<object>.SuccessResponse(
            new { },
            "If this email is registered, you will receive a reset code shortly."));
    }


    [HttpPost("reset-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new ResetPasswordCommand(
                request.Email,
                request.Otp,
                request.NewPassword,
                request.ConfirmPassword), ct);

        return result.ToActionResult(_ =>
            Ok(ApiResponse<object>.SuccessResponse(
                new { }, "Password reset successful.")));
    }

   

    [HttpPost("social-login")]
    public async Task<IActionResult> SocialLogin(
        [FromBody] SocialLoginRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new SocialLoginCommand(request.IdToken, request.Provider), ct);

        return result.ToActionResult(response =>
            Ok(ApiResponse<LoginResponse>.SuccessResponse(
                response, $"{request.Provider} login successful.")));
    }



    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(
        [FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new RefreshTokenQuery(request.RefreshToken, request.ExpiredAccessToken), ct);

        return result.ToActionResult(token =>
            Ok(ApiResponse<TokenResponse>.SuccessResponse(
                new TokenResponse(
                    token.AccessToken!,
                    token.RefreshToken!,
                    token.ExpiresOnUtc),
                "Token refreshed successfully.")));
    }
}


