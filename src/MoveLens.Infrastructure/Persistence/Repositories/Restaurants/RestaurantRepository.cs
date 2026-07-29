using Microsoft.EntityFrameworkCore;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Entities;

namespace MoveLens.Infrastructure.Persistence.Restaurants;

public sealed class RestaurantRepository(AppDbContext context) : IRestaurantRepository
{
    public async Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == id && r.IsActive, ct);

    public async Task<IReadOnlyList<Restaurant>> GetByGovernorateAsync(
        Guid governorateId,
        CancellationToken ct = default) =>
        await context.Restaurants
            .Where(r => r.IsActive && r.GovernorateId == governorateId)
            .OrderByDescending(r => r.AverageRating)
            .ToListAsync(ct);

    public async Task<bool> HasUserRatedAsync(
        Guid restaurantId, Guid userId, CancellationToken ct = default) =>
        await context.RestaurantRatings.AnyAsync(
            r => r.RestaurantId == restaurantId && r.UserId == userId, ct);

    public async Task AddAsync(Restaurant restaurant, CancellationToken ct = default)
    {
        await context.Restaurants.AddAsync(restaurant, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Restaurant restaurant, CancellationToken ct = default)
    {
        context.Restaurants.Update(restaurant);
        await context.SaveChangesAsync(ct);
    }

    public async Task AddRatingAsync(RestaurantRating rating, CancellationToken ct = default)
    {
        await context.RestaurantRatings.AddAsync(rating, ct);
        await context.SaveChangesAsync(ct);
    }
}
