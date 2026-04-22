using Microsoft.EntityFrameworkCore;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Entities;



namespace MoveLens.Infrastructure.Persistence.Repositories.Transport;

public sealed class TransportRouteRepository(AppDbContext context) : ITransportRouteRepository
{
    public async Task<TransportRoute?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.TransportRoutes
            .Include(r => r.FromStation).ThenInclude(s => s.Governorate)
            .Include(r => r.ToStation).ThenInclude(s => s.Governorate)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<TransportRoute>> GetAllActiveAsync(
        CancellationToken ct = default) =>
        await context.TransportRoutes
            .Include(r => r.FromStation).ThenInclude(s => s.Governorate)
            .Include(r => r.ToStation).ThenInclude(s => s.Governorate)
            .Where(r => r.IsActive)
            .ToListAsync(ct);

    public async Task AddAsync(TransportRoute route, CancellationToken ct = default)
    {
        await context.TransportRoutes.AddAsync(route, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(TransportRoute route, CancellationToken ct = default)
    {
        context.TransportRoutes.Update(route);
        await context.SaveChangesAsync(ct);
    }
}
