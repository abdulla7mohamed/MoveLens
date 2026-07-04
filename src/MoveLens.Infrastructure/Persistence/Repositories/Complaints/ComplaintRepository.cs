using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.DependencyInjection;
using MoveLens.Domain.Complaints.Abstractions;
using MoveLens.Domain.Complaints.Entities;
using MoveLens.Domain.Complaints.Enums;
using MoveLens.Infrastructure.Persistence;



namespace MoveLens.Infrastructure.Persistence.Repositories.Complaints;

public sealed class ComplaintRepository(AppDbContext context) : IComplaintRepository
{
    public async Task<Complaint?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Complaints.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<Complaint>> GetByUserAsync(
        Guid userId, CancellationToken ct = default) =>
        await context.Complaints
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAtUtc)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Complaint>> GetAllAsync(
        ComplaintStatus? status = null, CancellationToken ct = default)
    {
        var query = context.Complaints.AsQueryable();

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        return await query
            .OrderByDescending(c => c.CreatedAtUtc)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Complaint complaint, CancellationToken ct = default)
    {
        await context.Complaints.AddAsync(complaint, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Complaint complaint, CancellationToken ct = default)
    {
        context.Complaints.Update(complaint);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Complaint complaint, CancellationToken ct = default)
    {
        context.Complaints.Remove(complaint);
        await context.SaveChangesAsync(ct);
    }
}
