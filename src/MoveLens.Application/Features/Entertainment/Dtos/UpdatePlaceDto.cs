namespace MoveLens.Application.Features.Entertainment.Dtos;

public sealed record UpdatePlaceDto(
    string Name,
    string Description,
    MoveLens.Domain.Entertainment.Enums.PlaceCategory Category,
    string? Address,

    decimal EntryFeeEgp,
    int? DiscountPercent,

    string? OpeningHours,
    string? PhoneNumber,

    string? AvailableDays,

    List<string> Tags,
    List<string> Facilities,

    List<MoveLens.Domain.Entertainment.Enums.OutingMood> Moods,
    List<string> PhotoUrls
);
