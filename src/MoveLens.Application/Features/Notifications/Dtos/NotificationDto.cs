using MoveLens.Domain.Notifications.Enums;

namespace MoveLens.Application.Features.Notifications.Dtos;

public sealed record NotificationDto(
    Guid Id,
    NotificationType Type,
    string TypeName,
    string Title,
    string Body,
    Guid? ReferenceId,
    bool IsRead,
    DateTime CreatedAt);
