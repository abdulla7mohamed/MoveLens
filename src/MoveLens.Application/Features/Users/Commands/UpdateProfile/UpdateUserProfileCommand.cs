using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Users.Commands.UpdateProfile;

public sealed record UpdateUserProfileCommand(
    string IdentityId,
    string FullName,
    string PhoneNumber,
    string Email,
    string CurrentPassword,
    string NewPassword
) : IRequest<Result<Updated>>;