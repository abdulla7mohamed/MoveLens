using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Entities;
using System.Text.Json;



namespace MoveLens.Infrastructure.Persistence.Repositories.Transport;

public sealed class GovernorateRepository(AppDbContext context) : IGovernorateRepository
{
    public async Task<Governorate?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Governorates.FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task<IReadOnlyList<Governorate>> GetAllActiveAsync(CancellationToken ct = default) =>
        await context.Governorates
            .Where(g => g.IsActive)
            .OrderBy(g => g.Name)
            .ToListAsync(ct);

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default) =>
        await context.Governorates.AnyAsync(g => g.Name == name, ct);

    public async Task AddAsync(Governorate governorate, CancellationToken ct = default)
    {
        await context.Governorates.AddAsync(governorate, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Governorate governorate, CancellationToken ct = default)
    {
        context.Governorates.Update(governorate);
        await context.SaveChangesAsync(ct);
    }
}
