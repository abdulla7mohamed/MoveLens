using MoveLens.Domain.Common;

namespace MoveLens.Domain.Restaurants.Entities;

public sealed class RestaurantRating : Entity
{
    public Guid RestaurantId { get; private set; }
    public Guid UserId { get; private set; }
    public double Rating { get; private set; }
    public string? Review { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private RestaurantRating() { }

    public RestaurantRating(Guid id, Guid restaurantId, Guid userId, double rating, string? review)
        : base(id)
    {
        RestaurantId = restaurantId;
        UserId = userId;
        Rating = rating;
        Review = review?.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }
}
