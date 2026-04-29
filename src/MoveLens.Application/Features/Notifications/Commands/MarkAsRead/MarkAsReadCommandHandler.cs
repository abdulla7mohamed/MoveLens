using MediatR;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Notifications.Abstractions;
using MoveLens.Domain.Notifications.Errors;

namespace MoveLens.Application.Features.Notifications.Commands.MarkAsRead
{
    public sealed class MarkAsReadCommandHandler(
        INotificationRepository repo,
        IUser currentUser)
        : IRequestHandler<MarkAsReadCommand, Result<Updated>>
    {
        public async Task<Result<Updated>> Handle(
            MarkAsReadCommand command, CancellationToken ct)
        {
            var notification = await repo.GetByIdAsync(command.NotificationId, ct);
            if (notification is null)
                return NotificationErrors.NotFound(command.NotificationId);

           
            if (!Guid.TryParse(currentUser.Id, out var userId)
                || notification.UserId != userId)
                return Error.Forbidden("Notification.Forbidden",
                    "You cannot modify this notification.");

            notification.MarkAsRead();
            await repo.UpdateAsync(notification, ct);
            return Result.Updated;
        }
    }

}
