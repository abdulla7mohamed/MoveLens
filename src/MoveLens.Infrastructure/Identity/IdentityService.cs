using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Common.Models;
using MoveLens.Application.Features.Identity.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Users.Abstraction;
using MoveLens.Domain.Users.ValueObjects;
using DomainUser = MoveLens.Domain.Users.Entities.User;

namespace MoveLens.Infrastructure.Identity;

public sealed class IdentityService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IUserRepository userRepository,
    ILogger<IdentityService> logger)
    : IIdentityService
{
    public async Task<Result<AppUserDto>> CreateAsync(
        string email, string password, CancellationToken ct = default)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
            return Error.Conflict("Auth.EmailAlreadyExists",
                "An account with this email already exists.");

        var user = new AppUser { UserName = email, Email = email };
        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            var err = result.Errors.First();
            return Error.Validation(err.Code, err.Description);
        }

        await userManager.AddToRoleAsync(user, "User");
        return await BuildDtoAsync(user);
    }

    public async Task<Result<AppUserDto>> AuthenticateAsync(
        string email, string password, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return Error.Unauthorized("Auth.InvalidCredentials",
                "Email or password is incorrect.");

        var result = await signInManager.CheckPasswordSignInAsync(
            user, password, lockoutOnFailure: true);

        if (result.IsLockedOut)
            return Error.Forbidden("Auth.AccountLockedOut",
                "Account is locked. Please try again later.");

        if (!result.Succeeded)
            return Error.Unauthorized("Auth.InvalidCredentials",
                "Email or password is incorrect.");

        return await BuildDtoAsync(user);
    }

    public async Task<Result<AppUserDto>> GetUserByIdAsync(
        string userId, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return Error.NotFound("Auth.UserNotFound", "User not found.");

        return await BuildDtoAsync(user);
    }

    public async Task<bool> IsInRoleAsync(
        string userId, string role, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user is not null && await userManager.IsInRoleAsync(user, role);
    }

    public async Task<string?> GetUserNameAsync(
        string userId, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user?.UserName;
    }

    public async Task<Result<AppUserDto>> FindOrCreateSocialUserAsync(
        SocialUserInfo socialUser, CancellationToken ct = default)
    {
        var existing = await userManager.FindByEmailAsync(socialUser.Email);

        if (existing is not null)
        {
            await LinkProviderIfNeededAsync(existing, socialUser);
            return await BuildDtoAsync(existing);
        }

        var appUser = new AppUser
        {
            UserName = socialUser.Email,
            Email = socialUser.Email,
            EmailConfirmed = true,
        };

        var createResult = await userManager.CreateAsync(appUser);
        if (!createResult.Succeeded)
        {
            var err = createResult.Errors.First();
            return Error.Validation(err.Code, err.Description);
        }

        await userManager.AddToRoleAsync(appUser, "User");
        await userManager.AddLoginAsync(appUser, new UserLoginInfo(
            socialUser.Provider, socialUser.ProviderUserId, socialUser.Provider));

        var domainResult = DomainUser.Create(
            socialUser.FullName, appUser.Id, UserPreferences.Default);

        if (domainResult.IsError)
            return domainResult.Errors;

        await userRepository.AddAsync(domainResult.Value, ct);

        logger.LogInformation("Social user created: {Email} via {Provider}",
            socialUser.Email, socialUser.Provider);

        return await BuildDtoAsync(appUser);
    }

    private async Task LinkProviderIfNeededAsync(AppUser user, SocialUserInfo socialUser)
    {
        var logins = await userManager.GetLoginsAsync(user);
        if (!logins.Any(l => l.LoginProvider == socialUser.Provider &&
                             l.ProviderKey == socialUser.ProviderUserId))
        {
            await userManager.AddLoginAsync(user, new UserLoginInfo(
                socialUser.Provider, socialUser.ProviderUserId, socialUser.Provider));
        }
    }

    private async Task<AppUserDto> BuildDtoAsync(AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var claims = await userManager.GetClaimsAsync(user);
        return new AppUserDto(user.Id, user.Email!, roles, claims);
    }


    public async Task<Result<Updated>> UpdateIdentityUserAsync(
       string identityId,
       string? email,
       string? phoneNumber,
       string? currentPassword,
       string? newPassword,
       CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(identityId);
        if (user is null)
            return Error.NotFound("Identity.UserNotFound", "User not found.");

        
        if (!string.IsNullOrWhiteSpace(phoneNumber))
            user.PhoneNumber = phoneNumber;

       
        if (!string.IsNullOrWhiteSpace(email) &&
            !user.Email!.Equals(email, StringComparison.OrdinalIgnoreCase))
        {
            user.Email = email;
            user.UserName = email;
            user.EmailConfirmed = false; 
        }

      
        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            if (string.IsNullOrWhiteSpace(currentPassword))
                return Error.Validation("Identity.CurrentPasswordRequired",
                    "Current password is required to set a new password.");

            var changeResult = await userManager.ChangePasswordAsync(
                user, currentPassword, newPassword);
            if (!changeResult.Succeeded)
            {
                var err = changeResult.Errors.First();
                return Error.Validation(err.Code, err.Description);
            }
        }

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            var err = updateResult.Errors.First();
            return Error.Validation(err.Code, err.Description);
        }

        return Result.Updated;
    }
}