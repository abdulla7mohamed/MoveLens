using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Users.Abstraction;
using MoveLens.Domain.Users.Errors;

namespace MoveLens.Application.Features.Users.Commands.UpdateProfile;

public sealed class UpdateUserProfileCommandHandler(IUserRepository userRepository,IAppDbContext context,IIdentityService _identityService)
    : IRequestHandler<UpdateUserProfileCommand, Result<Updated>>
{
    public async Task<Result<Updated>> Handle(UpdateUserProfileCommand command, CancellationToken ct)
    {
      
        var user = await userRepository.FindByIdentityIdAsync(command.IdentityId, ct);
        if (user is null)
            return UserErrors.NotFound(command.IdentityId);

        var result = user.UpdateProfile(command.FullName);
        if (result.IsError)
            return result.Errors;

        var identityResult = await _identityService.UpdateIdentityUserAsync(
           command.IdentityId,
           command.Email,
           command.PhoneNumber,
           command.CurrentPassword,
           command.NewPassword,
           ct);

        await userRepository.UpdateAsync(user, ct);
        await context.SaveChangesAsync();
        return Result.Updated;
    }
}