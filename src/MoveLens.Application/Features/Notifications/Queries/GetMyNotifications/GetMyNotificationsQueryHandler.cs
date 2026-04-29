using MediatR;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Features.Notifications.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Notifications.Abstractions;

namespace MoveLens.Application.Features.Notifications.Queries.GetMyNotifications;

public sealed class GetMyNotificationsQueryHandler(
    INotificationRepository repo,
    IUser currentUser)
    : IRequestHandler<GetMyNotificationsQuery, Result<NotificationSummaryDto>>
{
    public async Task<Result<NotificationSummaryDto>> Handle(
        GetMyNotificationsQuery query, CancellationToken ct)
    {
        if (!Guid.TryParse(currentUser.Id, out var userId))
            return Error.Unauthorized("Auth.Unauthorized", "User is not authenticated.");

        var notifications = await repo.GetByUserAsync(userId, query.UnreadOnly, ct);
        var unreadCount = await repo.GetUnreadCountAsync(userId, ct);

        var dtos = notifications.Select(n => new NotificationDto(
            Id: n.Id,
            Type: n.Type,
            TypeName: n.Type.ToString(),
            Title: n.Title,
            Body: n.Body,
            ReferenceId: n.ReferenceId,
            IsRead: n.IsRead,
            CreatedAt: n.CreatedAt))
            .ToList();

        return new NotificationSummaryDto(
            TotalCount: dtos.Count,
            UnreadCount: unreadCount,
            Notifications: dtos);
    }
}