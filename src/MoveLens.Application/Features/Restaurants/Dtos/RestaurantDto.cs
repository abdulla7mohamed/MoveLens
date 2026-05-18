namespace MoveLens.Application.Features.Restaurants.Dtos;

public sealed record RestaurantDto(
    Guid Id,
    Guid GovernorateId,
    string Name,
    string Description,
    string PhoneNumber,
    string? Address,
    string? OpeningHours,
    double AverageRating,
    int RatingCount,
    List<string> PhotoUrls,
    List<RestaurantOfferDto> Offers);
public sealed record RestaurantCardDto(
    Guid Id,
    string Name,
    string? CoverPhotoUrl,
    string? Address,
    string? OpeningHours,
    bool IsOpenNow,           
    double AverageRating,
    int RatingCount,
    int? DiscountPercent,     
    bool HasActiveOffers,
    string StatusLabel);       


public sealed record RestaurantDetailDto(
    Guid Id,
    Guid GovernorateId,
    string Name,
    string Description,
    string PhoneNumber,
    string? Address,
    string? OpeningHours,
    bool IsOpenNow,
    double AverageRating,
    int RatingCount,
    List<string> PhotoUrls,
    List<string> Tags,          
    List<string> Facilities,     
    List<RestaurantOfferDto> ActiveOffers);



public sealed record RestaurantOfferDto(
    string Id,
    string Title,
    string Details,
    decimal? DiscountPercent,
    DateTime? ExpiresAt);


public sealed record RestaurantSummaryDto(
    Guid Id,
    string Name,
    double AverageRating,
    string? CoverPhotoUrl,
    string? Address,
    string? OpeningHours,
    bool HasActiveOffers);
