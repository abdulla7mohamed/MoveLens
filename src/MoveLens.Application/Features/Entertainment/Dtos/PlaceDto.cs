using MoveLens.Domain.Entertainment.Enums;

namespace MoveLens.Application.Features.Entertainment.Dtos;

public sealed record PlaceDto(
    Guid Id,
    Guid GovernorateId,
    string Name,
    string Description,
    PlaceCategory Category,
    string CategoryName,
    double Latitude,
    double Longitude,
    string? Address,
    double AverageRating,
    int RatingCount,
    List<string> PhotoUrls,
    List<string> Moods);
