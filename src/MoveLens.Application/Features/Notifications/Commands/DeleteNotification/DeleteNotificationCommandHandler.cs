using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Notifications.Abstractions;
using MoveLens.Domain.Notifications.Errors;

namespace MoveLens.Application.Features.Notifications.Commands.DeleteNotification;

public sealed class DeleteNotificationCommandHandler(
    INotificationRepository repo,
    ILogger<DeleteNotificationCommandHandler> logger)
    : IRequestHandler<DeleteNotificationCommand, Result<Deleted>>
{
    public async Task<Result<Deleted>> Handle(
        DeleteNotificationCommand command, CancellationToken ct)
    {
        var notification = await repo.GetByIdAsync(command.Id, ct);
        if (notification is null)
            return NotificationErrors.NotFound(command.Id);

        await repo.DeleteAsync(notification, ct);

        logger.LogInformation("Notification {Id} deleted", command.Id);
        return Result.Deleted;
    }
}
