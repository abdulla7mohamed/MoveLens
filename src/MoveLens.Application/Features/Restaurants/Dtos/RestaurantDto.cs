namespace MoveLens.Application.Features.Restaurants.Dtos;

public sealed record RestaurantDto(
    Guid Id,
    Guid GovernorateId,
    string Name,
    string Description,
    string PhoneNumber,
    double Latitude,
    double Longitude,
    string? Address,
    string? OpeningHours,
    double AverageRating,
    int RatingCount,
    List<string> PhotoUrls,
    List<RestaurantOfferDto> Offers,
    double? DistanceKm);
