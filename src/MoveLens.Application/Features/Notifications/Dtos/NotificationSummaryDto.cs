namespace MoveLens.Application.Features.Notifications.Dtos;

public sealed record NotificationSummaryDto(
    int TotalCount,
    int UnreadCount,
    List<NotificationDto> Notifications);