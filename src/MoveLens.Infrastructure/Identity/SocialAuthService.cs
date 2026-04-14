using Google.Apis.Auth;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MoveLens.Application.Common.Errors;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Application.Common.Models;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Identity;
using MoveLens.Infrastructure.Settings;
using System.Net.Http.Json;

namespace MoveLens.Infrastructure.Identity;

public sealed class SocialAuthService(
    IOptions<SocialAuthSettings> options,
    IHttpClientFactory httpClientFactory,
    ILogger<SocialAuthService> logger)
    : ISocialAuthService
{
    private readonly SocialAuthSettings _settings = options.Value;

    public async Task<Result<SocialUserInfo>> VerifyTokenAsync(         
        string idToken,
        SocialProvider provider,
        CancellationToken ct = default)
    {
        return provider switch
        {
            SocialProvider.Google => await VerifyGoogleAsync(idToken, ct),
            SocialProvider.Facebook => await VerifyFacebookAsync(idToken, ct),
            _ => ApplicationErrors.SocialAuth.ProviderNotSupported,
        };
    }


    private async Task<Result<SocialUserInfo>> VerifyGoogleAsync(
        string idToken, CancellationToken ct)
    {
        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(
                idToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = [_settings.Google.ClientId],
                });

            if (string.IsNullOrWhiteSpace(payload.Email))
            {
                logger.LogWarning("Google token valid but email missing");
                return ApplicationErrors.SocialAuth.EmailNotProvided;
            }

            return new SocialUserInfo(
                ProviderUserId: payload.Subject,
                Email: payload.Email,
                FullName: payload.Name ?? payload.Email,
                Provider: "Google");
        }
        catch (InvalidJwtException ex)
        {
            logger.LogWarning(ex, "Invalid Google JWT");
            return ApplicationErrors.SocialAuth.InvalidToken;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error verifying Google token");
            return ApplicationErrors.SocialAuth.TokenVerificationFailed;
        }
    }

    private async Task<Result<SocialUserInfo>> VerifyFacebookAsync(
        string accessToken, CancellationToken ct)
    {
        try
        {
            var client = httpClientFactory.CreateClient("Facebook");
            var appToken = $"{_settings.Facebook.AppId}|{_settings.Facebook.AppSecret}";

          
            var debug = await client.GetFromJsonAsync<FacebookDebugResponse>(
                $"debug_token?input_token={accessToken}&access_token={appToken}", ct);

            if (debug?.Data is null || !debug.Data.IsValid)
            {
                logger.LogWarning("Facebook token is invalid");
                return ApplicationErrors.SocialAuth.InvalidToken;
            }

            if (debug.Data.AppId != _settings.Facebook.AppId)
            {
                logger.LogWarning("Facebook token belongs to different app");
                return ApplicationErrors.SocialAuth.InvalidToken;
            }

            
            var fbUser = await client.GetFromJsonAsync<FacebookUserResponse>(
                $"me?fields=id,name,email&access_token={accessToken}", ct);

            if (fbUser is null)
                return ApplicationErrors.SocialAuth.TokenVerificationFailed;

            if (string.IsNullOrWhiteSpace(fbUser.Email))
            {
                logger.LogWarning("Facebook user {Id} has no email", fbUser.Id);
                return ApplicationErrors.SocialAuth.EmailNotProvided;
            }

            return new SocialUserInfo(
                ProviderUserId: fbUser.Id,
                Email: fbUser.Email,
                FullName: fbUser.Name ?? fbUser.Email,
                Provider: "Facebook");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error verifying Facebook token");
            return ApplicationErrors.SocialAuth.TokenVerificationFailed;
        }
    }

  
    private sealed class FacebookDebugResponse
    {
        public FacebookTokenData? Data { get; init; }
    }

    private sealed class FacebookTokenData
    {
        public string AppId { get; init; } = string.Empty;
        public bool IsValid { get; init; }
    }

    private sealed class FacebookUserResponse
    {
        public string Id { get; init; } = string.Empty;
        public string? Name { get; init; }
        public string? Email { get; init; }
    }
}