using MoveLens.Domain.Restaurants.Entities;

namespace MoveLens.Domain.Restaurants.Abstractions;

public interface IRestaurantRepository
{
    Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Restaurant>> GetNearbyAsync(
        Guid governorateId,
        double userLat,
        double userLng,
        double radiusKm,
        CancellationToken ct = default);

    Task<bool> HasUserRatedAsync(Guid restaurantId, Guid userId, CancellationToken ct = default);

    Task AddAsync(Restaurant restaurant, CancellationToken ct = default);
    Task UpdateAsync(Restaurant restaurant, CancellationToken ct = default);
    Task AddRatingAsync(RestaurantRating rating, CancellationToken ct = default);
}