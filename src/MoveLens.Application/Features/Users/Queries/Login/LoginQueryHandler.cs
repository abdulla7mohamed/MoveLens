using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Errors;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Application.Features.Identity;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Users.Abstraction;
using MoveLens.Domain.Users.Errors;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MoveLens.Application.Features.Users.Queries.Login;

public sealed class LoginQueryHandler(
    IIdentityService identityService,
    IOtpService otpService,
    ITokenProvider tokenProvider,
    IUserRepository userRepository,
    ILogger<LoginQueryHandler> logger)
    : IRequestHandler<LoginQuery, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(LoginQuery query, CancellationToken ct)
    {
        var isConfirmed = await otpService.IsEmailConfirmedAsync(query.Email, ct);
        if (!isConfirmed)
            return Error.Forbidden(
                "Auth.EmailNotConfirmed",
                "Please verify your email before logging in.");

        var authResult = await identityService.AuthenticateAsync(
            query.Email, query.Password, ct);
        if (authResult.IsError)
        {
            logger.LogWarning("Login failed for {Email}", query.Email);
            return authResult.Errors;
        }

        var user = await userRepository.FindByIdentityIdAsync(authResult.Value.UserId, ct);
        if (user is null)
            return ApplicationErrors.Auth.NotFound(authResult.Value.UserId);
        if (!user.IsActive)
            return UserErrors.AccountDeactivated;


        if (!string.IsNullOrWhiteSpace(query.DeviceToken))
            user.AddDeviceToken(query.DeviceToken);

        try
        {
            await userRepository.UpdateAsync(user, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "DB error for {user}", user);
            return Error.Unexpected("Database.Error", "Failed to save user.");
        }


        var tokenResult = await tokenProvider.GenerateJwtTokenAsync(authResult.Value, ct);
        if (tokenResult.IsError)
        {
            logger.LogError("Token gen failed for {UserId}", authResult.Value.UserId);
            return ApplicationErrors.Token.GenerationFailed;
        }

        return new LoginResponse
        {
            AccessToken = tokenResult.Value.AccessToken!,
            RefreshToken = tokenResult.Value.RefreshToken!,
            ExpiresOnUtc = tokenResult.Value.ExpiresOnUtc,
            User = new UserDto(user.Id, query.Email, user.FullName)
        };
    }
}