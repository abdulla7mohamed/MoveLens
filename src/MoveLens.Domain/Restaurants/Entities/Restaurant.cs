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
    public string? Address { get; private set; }
    public string? OpeningHours { get; private set; }
    public double AverageRating { get; private set; }
    public int RatingCount { get; private set; }
    public bool IsActive { get; private set; }

    // ── JSON Columns ──────────────────────────────────────────────────────────
    public List<string> PhotoUrls { get; private set; } = [];
    public List<RestaurantOffer> Offers { get; private set; } = [];

    /// <summary>Tag row in detail screen: ["Families", "Coffee", "Parking"]</summary>
    public List<string> Tags { get; private set; } = [];

    /// <summary>Facilities grid: ["Free Wi-Fi", "City View", "Free Parking"...]</summary>
    public List<string> Facilities { get; private set; } = [];

    private Restaurant() { }

    private Restaurant(
        Guid id, Guid governorateId,
        string name, string description, string phoneNumber,
        string? address, string? openingHours,
        List<string> photoUrls,
        List<string> tags,
        List<string> facilities)
        : base(id)
    {
        GovernorateId = governorateId;
        Name = name;
        Description = description;
        PhoneNumber = phoneNumber;
        Address = address;
        OpeningHours = openingHours;
        AverageRating = 0;
        RatingCount = 0;
        IsActive = true;
        AverageRating = 0;
        RatingCount = 0;
        IsActive = true;
        PhotoUrls = photoUrls.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();
        Offers = [];
        Tags = tags;
        Facilities = facilities;
    }

    public static Result<Restaurant> Create(
        Guid governorateId,
        string? name,
        string? description,
        string? phoneNumber,
        string? address,
        string? openingHours,
        List<string> photoUrls,
        List<string>? tags = null,
        List<string>? facilities = null,
        Guid? id = null)
    {
        if (governorateId == Guid.Empty)
            return RestaurantErrors.InvalidGovernorate;

        if (string.IsNullOrWhiteSpace(name))
            return RestaurantErrors.NameRequired;

        if (string.IsNullOrWhiteSpace(description))
            return RestaurantErrors.DescriptionRequired;

        if (string.IsNullOrWhiteSpace(phoneNumber))
            return RestaurantErrors.PhoneRequired;

        return new Restaurant(
            id ?? Guid.NewGuid(), governorateId,
            name.Trim(), description.Trim(), phoneNumber.Trim(),
            address?.Trim(), openingHours?.Trim(),
            photoUrls,
            tags ?? [],
            facilities ?? []);
    }

    public Result<Updated> AddOffer(
        string title, string details,
        decimal? discountPercent, DateTime? expiresAt)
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

    public Result<Updated> Update(
        string? name,
        string? description,
        string? phoneNumber,
        string? address,
        string? openingHours,
        List<string> photoUrls,
        List<string>? tags = null,
        List<string>? facilities = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return RestaurantErrors.NameRequired;

        if (string.IsNullOrWhiteSpace(description))
            return RestaurantErrors.DescriptionRequired;

        if (string.IsNullOrWhiteSpace(phoneNumber))
            return RestaurantErrors.PhoneRequired;

        Name = name.Trim();
        Description = description.Trim();
        PhoneNumber = phoneNumber.Trim();
        Address = address?.Trim();
        OpeningHours = openingHours?.Trim();
        PhotoUrls = photoUrls.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();
        Tags = tags ?? [];
        Facilities = facilities ?? [];

        return Result.Updated;
    }
}

public sealed record RestaurantOffer(
    string Id,
    string Title,
    string Details,
    decimal? DiscountPercent,
    DateTime CreatedAt,
    DateTime? ExpiresAt);
