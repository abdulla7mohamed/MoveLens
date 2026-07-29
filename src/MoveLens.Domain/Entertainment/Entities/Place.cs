using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Entertainment.Errors;
using EntertainmentMood = MoveLens.Domain.Entertainment.Enums.OutingMood;

namespace MoveLens.Domain.Entertainment.Entities;

public sealed class Place : AuditableEntity
{
    public Guid GovernorateId { get; private set; }
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public PlaceCategory Category { get; private set; }
    public string? Address { get; private set; }


    public decimal EntryFeeEgp { get; private set; }

    public int? DiscountPercent { get; private set; }


    public int VisitorsCount { get; private set; }

    public string AvailableDays { get; private set; } = "Available Daily";


    public List<string> Tags { get; private set; } = [];


    public List<string> Facilities { get; private set; } = [];


    public string? OpeningHours { get; private set; }


    public string? PhoneNumber { get; private set; }

    public double AverageRating { get; private set; }
    public int RatingCount { get; private set; }
    public bool IsActive { get; private set; }


    public List<EntertainmentMood> Moods { get; private set; } = [];
    public List<string> PhotoUrls { get; private set; } = [];

    private Place() { }

    private Place(
        Guid id, Guid governorateId,
        string name, string description,
        PlaceCategory category,
        string? address,
        decimal entryFeeEgp, int? discountPercent,
        int visitorsCount, string availableDays,
        List<string> tags, List<string> facilities,
        string? openingHours, string? phoneNumber,
        List<EntertainmentMood> moods, List<string> photoUrls)
        : base(id)
    {
        GovernorateId = governorateId;
        Name = name;
        Description = description;
        Category = category;
        Address = address;
        EntryFeeEgp = entryFeeEgp;
        DiscountPercent = discountPercent;
        VisitorsCount = visitorsCount;
        AvailableDays = availableDays;
        Tags = tags;
        Facilities = facilities;
        OpeningHours = openingHours;
        PhoneNumber = phoneNumber;
        AverageRating = 0;
        EntryFeeEgp = entryFeeEgp;
        DiscountPercent = discountPercent;
        VisitorsCount = visitorsCount;
        AvailableDays = availableDays;
        Tags = tags;
        Facilities = facilities;
        OpeningHours = openingHours;
        PhoneNumber = phoneNumber;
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
        string? address,
        List<EntertainmentMood> moods,
        List<string> photoUrls,
        decimal entryFeeEgp = 0m,
        int? discountPercent = null,
        int visitorsCount = 0,
        string? availableDays = null,
        List<string>? tags = null,
        List<string>? facilities = null,
        string? openingHours = null,
        string? phoneNumber = null,
        Guid? id = null)
    {
        if (governorateId == Guid.Empty)
            return PlaceErrors.InvalidGovernorate;

        if (string.IsNullOrWhiteSpace(name))
            return PlaceErrors.NameRequired;

        if (string.IsNullOrWhiteSpace(description))
            return PlaceErrors.DescriptionRequired;


        if (moods.Count == 0)
            return PlaceErrors.MoodsRequired;

        return new Place(
            id ?? Guid.NewGuid(), governorateId,
            name.Trim(), description.Trim(),
            category, address?.Trim(),
            entryFeeEgp, discountPercent,
            visitorsCount, string.IsNullOrWhiteSpace(availableDays) ? "Available Daily" : availableDays.Trim(),
            tags ?? [], facilities ?? [], openingHours?.Trim(),
            phoneNumber?.Trim(), moods, photoUrls);
    }

    public Result<Updated> AddRating(double rating)
    {
        if (rating is < 1 or > 5)
            return PlaceErrors.InvalidRating;

        AverageRating = ((AverageRating * RatingCount) + rating) / (RatingCount + 1);
        RatingCount++;
        return Result.Updated;
    }

    public void IncrementVisitors() => VisitorsCount++;
    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;

    public Result<Updated> Update(
        string? name,
        string? description,
        PlaceCategory category,
        string? address,
        List<EntertainmentMood> moods,
        List<string> photoUrls,
        decimal entryFeeEgp = 0m,
        int? discountPercent = null,
        string? availableDays = null,
        List<string>? tags = null,
        List<string>? facilities = null,
        string? openingHours = null,
        string? phoneNumber = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return PlaceErrors.NameRequired;

        if (string.IsNullOrWhiteSpace(description))
            return PlaceErrors.DescriptionRequired;

        if (moods.Count == 0)
            return PlaceErrors.MoodsRequired;

        Name = name.Trim();
        Description = description.Trim();
        Category = category;
        Address = address?.Trim();
        EntryFeeEgp = entryFeeEgp;
        DiscountPercent = discountPercent;
        AvailableDays = string.IsNullOrWhiteSpace(availableDays) ? "Available Daily" : availableDays.Trim();
        Tags = tags ?? [];
        Facilities = facilities ?? [];
        OpeningHours = openingHours?.Trim();
        PhoneNumber = phoneNumber?.Trim();
        Moods = moods.Distinct().ToList();
        PhotoUrls = photoUrls.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();

        return Result.Updated;
    }
}
