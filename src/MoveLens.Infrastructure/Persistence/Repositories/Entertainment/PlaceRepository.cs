using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.DependencyInjection;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Infrastructure.Persistence;
using System.Text.Json;

namespace MoveLens.Infrastructure.Persistence.Repositories.Entertainment;

public sealed class PlaceRepository(AppDbContext context) : IPlaceRepository
{
    public async Task<Place?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Places
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive, ct);

    public async Task<IReadOnlyList<Place>> GetByCategoryAsync(
        Guid governorateId,
        PlaceCategory? category = null,
        CancellationToken ct = default)
    {
        var query = context.Places
            .Where(p => p.IsActive && p.GovernorateId == governorateId);

        if (category.HasValue)
            query = query.Where(p => p.Category == category.Value);

        return await query
            .OrderByDescending(p => p.AverageRating)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Place>> GetByMoodAsync(
        Guid governorateId,
        OutingMood mood,
        CancellationToken ct = default)
    {
    
        return await context.Places
            .Where(p => p.IsActive
                     && p.GovernorateId == governorateId
                     && p.Moods.Contains(mood))
            .OrderByDescending(p => p.AverageRating)
            .ToListAsync(ct);
    }

    public async Task<bool> HasUserRatedAsync(
        Guid placeId, Guid userId, CancellationToken ct = default) =>
        await context.PlaceRatings.AnyAsync(
            r => r.PlaceId == placeId && r.UserId == userId, ct);

    public async Task AddAsync(Place place, CancellationToken ct = default)
    {
        await context.Places.AddAsync(place, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Place place, CancellationToken ct = default)
    {
        context.Places.Update(place);
        await context.SaveChangesAsync(ct);
    }

    public async Task AddRatingAsync(PlaceRating rating, CancellationToken ct = default)
    {
        await context.PlaceRatings.AddAsync(rating, ct);
        await context.SaveChangesAsync(ct);
    }
}

