using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Entertainment.Enums;

namespace MoveLens.Application.Features.Entertainment.Dtos;

public sealed record PlaceDto(
    Guid Id,
    Guid GovernorateId,
    string Name,
    string Description,
    PlaceCategory Category,
    string CategoryName,
    string? Address,
    double AverageRating,
    int RatingCount,
    List<string> PhotoUrls,
    List<string> Moods);
public sealed record PlaceCardDto(
    Guid Id,
    string Name,
    string CategoryName,
    string? CoverPhotoUrl,
    string? Address,
    decimal EntryFeeEgp,
    int? DiscountPercent,   
    bool HasDiscount,
    double AverageRating,
    int RatingCount,      
    int VisitorsCount,     
    string AvailableDays,    
    bool IsMostPopular,    
    bool IsActive);


public sealed record PlaceDetailDto(
    Guid Id,
    string Name,
    string Description,
    string CategoryName,
    string? Address,
    string? PhoneNumber,
    string? OpeningHours,
    bool IsOpenNow,
    decimal EntryFeeEgp,
    int? DiscountPercent,
    double AverageRating,
    int RatingCount,
    int VisitorsCount,
    string AvailableDays,
    List<string> Tags,            
    List<string> Facilities,      
    List<string> PhotoUrls,
    List<string> Moods);



public sealed record HomeScreenDto(
    HeroBannerDto HeroBanner,
    List<RestaurantCardDto> TopRestaurants,
    TripOfDaySummaryDto? SuggestedTrip,
    List<MoodCardDto> ExploreByMood);

public sealed record HeroBannerDto(
    string Title,
    string Subtitle,
    string CtaText,
    string? ImageUrl);

public sealed record MoodCardDto(
    OutingMood Mood,
    string MoodName,
    string Description,
    string? ImageUrl);


public sealed record PlacesByMoodDto(
    string MoodName,
    int TotalCount,
    List<PlaceCardDto> Places);

public sealed record PlacesByCategoryDto(
    string CategoryName,
    int TotalCount,
    List<PlaceCardDto> Places);


public sealed record TripOfDaySummaryDto(
    string Title,
    string Description,
    int DurationHours,
    decimal TotalCost,
    string? CoverImageUrl,
    string MoodLabel);