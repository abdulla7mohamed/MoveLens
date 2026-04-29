using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Notifications.Abstractions;
using MoveLens.Domain.Notifications.Entities;

// ══════════════════════════════════════════════════════════════════════════════
// POST /api/admin/notifications/send  (Admin — broadcast or single user)
// ══════════════════════════════════════════════════════════════════════════════

namespace MoveLens.Application.Features.Notifications.Commands.SendNotification;

public sealed class SendNotificationCommandHandler(
    INotificationRepository repo,
    ILogger<SendNotificationCommandHandler> logger)
    : IRequestHandler<SendNotificationCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        SendNotificationCommand command, CancellationToken ct)
    {
        var result = Notification.Create(
            command.UserId, command.Type,
            command.Title, command.Body,
            command.ReferenceId);

        if (result.IsError) return result.Errors;

        await repo.AddAsync(result.Value, ct);

        logger.LogInformation(
            "Notification sent to user {UserId} | Type: {Type}",
            command.UserId, command.Type);

        return result.Value.Id;
    }
}
