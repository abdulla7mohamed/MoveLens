using MoveLens.Domain.Common;

namespace MoveLens.Domain.Entertainment.Entities;

public sealed class PlaceRating : Entity
{
    public Guid PlaceId { get; private set; }
    public Guid UserId { get; private set; }
    public double Rating { get; private set; }
    public string? Review { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private PlaceRating() { }

    public PlaceRating(Guid id, Guid placeId, Guid userId, double rating, string? review)
        : base(id)
    {
        PlaceId = placeId;
        UserId = userId;
        Rating = rating;
        Review = review?.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }
}