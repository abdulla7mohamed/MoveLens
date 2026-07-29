using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Domain.Notifications.Abstractions;
using MoveLens.Domain.Notifications.Entities;
using MoveLens.Infrastructure.Persistence;
using System.Net.Http.Json;


namespace MoveLens.Infrastructure.Persistence.Repositories.Notifications;

public sealed class NotificationRepository(AppDbContext context) : INotificationRepository
{
    public async Task<IReadOnlyList<Notification>> GetByUserAsync(
        Guid userId, bool unreadOnly = false, CancellationToken ct = default)
    {
        var query = context.Notifications
            .Where(n => n.UserId == userId);

        if (unreadOnly)
            query = query.Where(n => !n.IsRead);

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Notifications.FirstOrDefaultAsync(n => n.Id == id, ct);

    public async Task<int> GetUnreadCountAsync(Guid userId, CancellationToken ct = default) =>
        await context.Notifications
            .CountAsync(n => n.UserId == userId && !n.IsRead, ct);

    public async Task AddAsync(Notification notification, CancellationToken ct = default)
    {
        await context.Notifications.AddAsync(notification, ct);
    }

    public async Task UpdateAsync(Notification notification, CancellationToken ct = default)
    {
        context.Notifications.Update(notification);

    }

    public async Task MarkAllAsReadAsync(Guid userId, CancellationToken ct = default)
    {
        await context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), ct);
    }

    public async Task DeleteAsync(Notification notification, CancellationToken ct = default)
    {
        context.Notifications.Remove(notification);
        await context.SaveChangesAsync(ct);
    }
}
