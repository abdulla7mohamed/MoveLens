using MoveLens.Domain.Entertainment.Enums;

namespace MoveLens.Application.Features.Entertainment.Dtos;

public sealed record PlaceSummaryDto(
    Guid Id,
    string Name,
    PlaceCategory Category,
    string CategoryName,
    double AverageRating,
    string? CoverPhotoUrl,
    string? Address);