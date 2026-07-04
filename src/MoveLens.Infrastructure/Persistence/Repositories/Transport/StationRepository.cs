using Microsoft.EntityFrameworkCore;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Entities;



namespace MoveLens.Infrastructure.Persistence.Repositories.Transport;

public sealed class StationRepository(AppDbContext context) : IStationRepository
{
    public async Task<Station?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Stations
            .Include(s => s.Governorate)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<Station>> GetAllActiveAsync(CancellationToken ct = default) =>
        await context.Stations
            .Include(s => s.Governorate)
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Station>> GetByGovernorateAsync(
        Guid governorateId, CancellationToken ct = default) =>
        await context.Stations
            .Include(s => s.Governorate)
            .Where(s => s.IsActive && s.GovernorateId == governorateId)
            .OrderBy(s => s.Name)
            .ToListAsync(ct);

    public async Task<bool> ExistsByNameAsync(
        Guid governorateId, string name, CancellationToken ct = default) =>
        await context.Stations.AnyAsync(
            s => s.GovernorateId == governorateId && s.Name == name, ct);

    public async Task AddAsync(Station station, CancellationToken ct = default)
    {
        await context.Stations.AddAsync(station, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Station station, CancellationToken ct = default)
    {
        context.Stations.Update(station);
        await context.SaveChangesAsync(ct);
    }
}
