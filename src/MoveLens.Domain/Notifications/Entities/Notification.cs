using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Notifications.Enums;
using MoveLens.Domain.Notifications.Errors;

namespace MoveLens.Domain.Notifications.Entities;

public sealed class Notification : Entity
{
    public Guid UserId { get; private set; }
    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = default!;
    public string Body { get; private set; } = default!;

    public Guid? ReferenceId { get; private set; }

    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Notification() { }

    private Notification(
        Guid id, Guid userId, NotificationType type,
        string title, string body, Guid? referenceId)
        : base(id)
    {
        UserId = userId;
        Type = type;
        Title = title;
        Body = body;
        ReferenceId = referenceId;
        IsRead = false;
        CreatedAt = DateTime.UtcNow;
    }

    public static Result<Notification> Create(
        Guid userId,
        NotificationType type,
        string? title,
        string? body,
        Guid? referenceId = null)
    {
        if (userId == Guid.Empty)
            return NotificationErrors.InvalidUser;

        if (string.IsNullOrWhiteSpace(title))
            return NotificationErrors.TitleRequired;

        if (string.IsNullOrWhiteSpace(body))
            return NotificationErrors.BodyRequired;

        return new Notification(
            Guid.NewGuid(), userId, type,
            title.Trim(), body.Trim(), referenceId);
    }

    public void MarkAsRead() => IsRead = true;
}