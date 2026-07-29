namespace MoveLens.Application.Features.Restaurants.Dtos;

public sealed record UpdateRestaurantDto(
    string Name,
    string Description,
    string PhoneNumber,
    string? Address,
    string? OpeningHours,
    List<string> PhotoUrls,
    List<string>? Tags = null,
    List<string>? Facilities = null
);
