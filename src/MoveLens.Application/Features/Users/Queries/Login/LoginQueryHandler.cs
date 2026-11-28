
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
using System.Diagnostics;

namespace MoveLens.Application.Features.Users.Queries.Login;

public sealed class LoginQueryHandler(
    IIdentityService identityService,
    IOtpService otpService,
    ITokenProvider tokenProvider,
    IUserRepository userRepository,
    ILogger<LoginQueryHandler> logger)
    : IRequestHandler<LoginQuery, Result<LoginResponse>>
{
    private static readonly ActivitySource ActivitySource =
        new("MoveLens.Application");

    // ==========================================
    // OpenTelemetry Helpers
    // ==========================================

    private static async Task<T> TraceAsync<T>(
        string operationName,
        string layer,
        Func<Task<T>> operation)
    {
        using var activity = ActivitySource.StartActivity(
            operationName,
            ActivityKind.Internal);

        activity?.SetTag("movelens.layer", layer);

        try
        {
            return await operation();
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error);
            activity?.SetTag("error.type", ex.GetType().FullName);

            throw;
        }
    }

    private static async Task TraceActionAsync(
        string operationName,
        string layer,
        Func<Task> operation)
    {
        using var activity = ActivitySource.StartActivity(
            operationName,
            ActivityKind.Internal);

        activity?.SetTag("movelens.layer", layer);

        try
        {
            await operation();
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error);
            activity?.SetTag("error.type", ex.GetType().FullName);

            throw;
        }
    }

    // ==========================================
    // Login Handler
    // ==========================================

    public async Task<Result<LoginResponse>> Handle(
        LoginQuery query,
        CancellationToken ct)
    {
        // STEP 1: OTP Service

        var isConfirmed = await TraceAsync(
            "OtpService.IsEmailConfirmedAsync",
            "Service",
            () => otpService.IsEmailConfirmedAsync(
                query.Email,
                ct));

        if (!isConfirmed)
        {
            return Error.Forbidden(
                "Auth.EmailNotConfirmed",
                "Please verify your email before logging in.");
        }

        // STEP 2: Identity Service

        var authResult = await TraceAsync(
            "IdentityService.AuthenticateAsync",
            "Service",
            () => identityService.AuthenticateAsync(
                query.Email,
                query.Password,
                ct));

        if (authResult.IsError)
        {
            logger.LogWarning(
                "Login failed for {Email}",
                query.Email);

            return authResult.Errors;
        }

        // STEP 3: User Repository - Find User

        var user = await TraceAsync(
            "UserRepository.FindByIdentityIdAsync",
            "Repository",
            () => userRepository.FindByIdentityIdAsync(
                authResult.Value.UserId,
                ct));

        if (user is null)
        {
            return ApplicationErrors.Auth.NotFound(
                authResult.Value.UserId);
        }

        if (!user.IsActive)
        {
            return UserErrors.AccountDeactivated;
        }

        // STEP 4: Update Device Token

        if (!string.IsNullOrWhiteSpace(query.DeviceToken))
        {
            user.AddDeviceToken(query.DeviceToken);
        }

        // STEP 5: User Repository - Update User

        try
        {
            await TraceActionAsync(
                "UserRepository.UpdateAsync",
                "Repository",
                () => userRepository.UpdateAsync(user, ct));
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "DB error for {user}",
                user);

            return Error.Unexpected(
                "Database.Error",
                "Failed to save user.");
        }

        // STEP 6: Token Provider

        var tokenResult = await TraceAsync(
            "TokenProvider.GenerateJwtTokenAsync",
            "Service",
            () => tokenProvider.GenerateJwtTokenAsync(
                authResult.Value,
                ct));

        if (tokenResult.IsError)
        {
            logger.LogError(
                "Token gen failed for {UserId}",
                authResult.Value.UserId);

            return ApplicationErrors.Token.GenerationFailed;
        }

        // STEP 7: Return Login Response

        return new LoginResponse
        {
            AccessToken = tokenResult.Value.AccessToken!,
            RefreshToken = tokenResult.Value.RefreshToken!,
            ExpiresOnUtc = tokenResult.Value.ExpiresOnUtc,
            User = new UserDto(
                user.Id,
                query.Email,
                user.FullName)
        };
    }
}
