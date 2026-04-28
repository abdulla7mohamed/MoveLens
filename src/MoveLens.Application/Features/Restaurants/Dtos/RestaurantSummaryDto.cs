namespace MoveLens.Application.Features.Restaurants.Dtos;

public sealed record RestaurantSummaryDto(
    Guid Id,
    string Name,
    double AverageRating,
    string? CoverPhotoUrl,
    string? Address,
    string? OpeningHours,
    double? DistanceKm,
    bool HasActiveOffers);
