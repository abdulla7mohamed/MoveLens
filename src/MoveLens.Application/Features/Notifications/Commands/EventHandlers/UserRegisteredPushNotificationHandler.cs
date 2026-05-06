using MediatR;
using MoveLens.Domain.Events;
using MoveLens.Domain.Notifications.Abstractions;
using MoveLens.Domain.Notifications.Entities;
using MoveLens.Domain.Notifications.Enums;

public sealed partial class UserRegisteredNotificationHandler
    : INotificationHandler<UserRegisteredEvent>
{
    private readonly INotificationRepository _repo;

    public UserRegisteredNotificationHandler(INotificationRepository repo)
        => _repo = repo;

    public async Task Handle(UserRegisteredEvent e, CancellationToken ct)
    {
        var notification = Notification.Create(
            e.UserId,
            NotificationType.SystemMessage,
            "🎉 Welcome",
            "Your account has been created");

        if (!notification.IsError)
            await _repo.AddAsync(notification.Value, ct);


 
    }
}