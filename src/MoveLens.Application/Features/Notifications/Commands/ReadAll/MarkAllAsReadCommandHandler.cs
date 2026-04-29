using MediatR;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Notifications.Abstractions;

namespace MoveLens.Application.Features.Notifications.Commands.ReadAll
{
    public sealed class MarkAllAsReadCommandHandler(
        INotificationRepository repo,
        IUser currentUser)
        : IRequestHandler<MarkAllAsReadCommand, Result<Updated>>
    {
        public async Task<Result<Updated>> Handle(
            MarkAllAsReadCommand command, CancellationToken ct)
        {
            if (!Guid.TryParse(currentUser.Id, out var userId))
                return Error.Unauthorized("Auth.Unauthorized", "User is not authenticated.");

            await repo.MarkAllAsReadAsync(userId, ct);
            return Result.Updated;
        }
    }
}
