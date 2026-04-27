using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Entertainment.Errors;
using MoveLens.Domain.Users.Enums;
using OutingMood = MoveLens.Domain.Entertainment.Enums.OutingMood;

namespace MoveLens.Domain.Entertainment.Entities;

public sealed class Place : AuditableEntity
{
    public Guid GovernorateId { get; private set; }
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public PlaceCategory Category { get; private set; }
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public string? Address { get; private set; }
    public double AverageRating { get; private set; }
    public int RatingCount { get; private set; }
    public bool IsActive { get; private set; }

    // ✅ JSON columns — no extra tables, no joins
    public List<OutingMood> Moods { get; private set; } = [];
    public List<string> PhotoUrls { get; private set; } = [];

    private Place() { }

    private Place(
        Guid id, Guid governorateId,
        string name, string description,
        PlaceCategory category,
        double latitude, double longitude,
        string? address,
        List<OutingMood> moods,
        List<string> photoUrls)
        : base(id)
    {
        GovernorateId = governorateId;
        Name = name;
        Description = description;
        Category = category;
        Latitude = latitude;
        Longitude = longitude;
        Address = address;
        AverageRating = 0;
        RatingCount = 0;
        IsActive = true;
        Moods = moods.Distinct().ToList();
        PhotoUrls = photoUrls.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();
    }

    public static Result<Place> Create(
        Guid governorateId,
        string? name,
        string? description,
        PlaceCategory category,
        double latitude, double longitude,
        string? address,
        List<OutingMood> moods,
        List<string> photoUrls)
    {
        if (governorateId == Guid.Empty)
            return PlaceErrors.InvalidGovernorate;

        if (string.IsNullOrWhiteSpace(name))
            return PlaceErrors.NameRequired;

        if (string.IsNullOrWhiteSpace(description))
            return PlaceErrors.DescriptionRequired;

        if (latitude is < -90 or > 90 || longitude is < -180 or > 180)
            return PlaceErrors.InvalidCoordinates;

        if (moods.Count == 0)
            return PlaceErrors.MoodsRequired;

        return new Place(
            Guid.NewGuid(), governorateId,
            name.Trim(), description.Trim(),
            category, latitude, longitude,
            address?.Trim(),
            moods, photoUrls);
    }

    public Result<Updated> AddRating(double rating)
    {
        if (rating is < 1 or > 5)
            return PlaceErrors.InvalidRating;

        AverageRating = ((AverageRating * RatingCount) + rating) / (RatingCount + 1);
        RatingCount++;
        return Result.Updated;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
