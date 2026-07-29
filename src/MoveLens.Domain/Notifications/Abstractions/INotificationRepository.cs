using MoveLens.Domain.Notifications.Entities;
using MoveLens.Domain.Notifications.Enums;

namespace MoveLens.Domain.Notifications.Abstractions;

public interface INotificationRepository
{
    Task<IReadOnlyList<Notification>> GetByUserAsync(
        Guid userId,
        bool unreadOnly = false,
        CancellationToken ct = default);

    Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(Notification notification, CancellationToken ct = default);
    Task UpdateAsync(Notification notification, CancellationToken ct = default);
    Task MarkAllAsReadAsync(Guid userId, CancellationToken ct = default);

    Task DeleteAsync(Notification notification, CancellationToken ct = default);
}