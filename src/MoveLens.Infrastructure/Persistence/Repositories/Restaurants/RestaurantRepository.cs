using Microsoft.EntityFrameworkCore;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Entities;


namespace MoveLens.Infrastructure.Persistence.Restaurants;
public sealed class RestaurantRepository(AppDbContext context) : IRestaurantRepository
{
    public async Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == id && r.IsActive, ct);

    public async Task<IReadOnlyList<Restaurant>> GetNearbyAsync(
        Guid governorateId,
        double userLat, double userLng,
        double radiusKm,
        CancellationToken ct = default)
    {
        var all = await context.Restaurants
            .Where(r => r.IsActive && r.GovernorateId == governorateId)
            .ToListAsync(ct);

        return all
            .Where(r => CalculateDistance(userLat, userLng, r.Latitude, r.Longitude) <= radiusKm)
            .ToList();
    }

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

    private static double CalculateDistance(
        double lat1, double lng1, double lat2, double lng2)
    {
        const double R = 6371;
        var dLat = ToRad(lat2 - lat1);
        var dLng = ToRad(lng2 - lng1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2))
              * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a)); 
    }

    private static double ToRad(double deg) => deg * Math.PI / 180;
}
