using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Errors;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Users.Abstraction;

namespace MoveLens.Application.Features.Identity.Commands.SocialLogin
{
    public sealed class SocialLoginCommandHandler(
        ISocialAuthService socialAuthService,
        IIdentityService identityService,
        ITokenProvider tokenProvider,
        IUserRepository userRepository,
        IAppDbContext context,
        ILogger<SocialLoginCommandHandler> logger)
        : IRequestHandler<SocialLoginCommand, Result<LoginResponse>>
    {
        public async Task<Result<LoginResponse>> Handle(SocialLoginCommand command, CancellationToken ct)
        {
            var verifyResult = await socialAuthService.VerifyTokenAsync(
                command.IdToken, command.Provider, ct);
            if (verifyResult.IsError)
            {
                logger.LogWarning("Social token failed for {Provider}", command.Provider);
                return verifyResult.Errors;
            }

            var appUserResult = await identityService.FindOrCreateSocialUserAsync(
                verifyResult.Value, ct);
            if (appUserResult.IsError)
                return appUserResult.Errors;

            await context.SaveChangesAsync();

            var domainUser = await userRepository.FindByIdentityIdAsync(
                appUserResult.Value.UserId, ct);
            if (domainUser is not null && !domainUser.IsActive)
                return Error.Forbidden("Auth.AccountDeactivated", "This account has been deactivated.");

            var tokenResult = await tokenProvider.GenerateJwtTokenAsync(appUserResult.Value, ct);
            if (tokenResult.IsError)
            {
                logger.LogError("Token gen failed after social login");
                return ApplicationErrors.Token.GenerationFailed;
            }

            await context.SaveChangesAsync();
            return new LoginResponse
            {
                AccessToken = tokenResult.Value.AccessToken!,
                RefreshToken = tokenResult.Value.RefreshToken!,
                ExpiresOnUtc = tokenResult.Value.ExpiresOnUtc,
                User = new UserDto(
                    domainUser?.Id ?? Guid.Empty,
                    appUserResult.Value.Email,
                    domainUser?.FullName ?? verifyResult.Value.FullName)
            };
        }
    }
}
