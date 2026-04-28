using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Errors;

namespace MoveLens.Domain.Restaurants.Entities;

public sealed class Restaurant : AuditableEntity
{
    public Guid GovernorateId { get; private set; }
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public string PhoneNumber { get; private set; } = default!;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public string? Address { get; private set; }
    public string? OpeningHours { get; private set; }
    public double AverageRating { get; private set; }
    public int RatingCount { get; private set; }
    public bool IsActive { get; private set; }

    public List<string> PhotoUrls { get; private set; } = [];
    public List<RestaurantOffer> Offers { get; private set; } = [];

    private Restaurant() { }

    private Restaurant(
        Guid id, Guid governorateId,
        string name, string description, string phoneNumber,
        double latitude, double longitude,
        string? address, string? openingHours,
        List<string> photoUrls)
        : base(id)
    {
        GovernorateId = governorateId;
        Name = name;
        Description = description;
        PhoneNumber = phoneNumber;
        Latitude = latitude;
        Longitude = longitude;
        Address = address;
        OpeningHours = openingHours;
        AverageRating = 0;
        RatingCount = 0;
        IsActive = true;
        PhotoUrls = photoUrls.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();
        Offers = [];
    }

    public static Result<Restaurant> Create(
        Guid governorateId,
        string? name,
        string? description,
        string? phoneNumber,
        double latitude,
        double longitude,
        string? address,
        string? openingHours,
        List<string> photoUrls)
    {
        if (governorateId == Guid.Empty)
            return RestaurantErrors.InvalidGovernorate;

        if (string.IsNullOrWhiteSpace(name))
            return RestaurantErrors.NameRequired;

        if (string.IsNullOrWhiteSpace(description))
            return RestaurantErrors.DescriptionRequired;

        if (string.IsNullOrWhiteSpace(phoneNumber))
            return RestaurantErrors.PhoneRequired;

        if (latitude is < -90 or > 90 || longitude is < -180 or > 180)
            return RestaurantErrors.InvalidCoordinates;

        return new Restaurant(
            Guid.NewGuid(), governorateId,
            name.Trim(), description.Trim(), phoneNumber.Trim(),
            latitude, longitude,
            address?.Trim(), openingHours?.Trim(),
            photoUrls);
    }

    public Result<Updated> AddOffer(string title, string details, decimal? discountPercent, DateTime? expiresAt)
    {
        if (string.IsNullOrWhiteSpace(title))
            return RestaurantErrors.OfferTitleRequired;

        Offers.Add(new RestaurantOffer(
            Guid.NewGuid().ToString(),
            title.Trim(),
            details?.Trim() ?? string.Empty,
            discountPercent,
            DateTime.UtcNow,
            expiresAt));

        return Result.Updated;
    }

    public Result<Updated> AddRating(double rating)
    {
        if (rating is < 1 or > 5)
            return RestaurantErrors.InvalidRating;

        AverageRating = ((AverageRating * RatingCount) + rating) / (RatingCount + 1);
        RatingCount++;
        return Result.Updated;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;

}
public sealed record RestaurantOffer(
    string Id,
    string Title,
    string Details,
    decimal? DiscountPercent,
    DateTime CreatedAt,
    DateTime? ExpiresAt);