namespace MoveLens.Application.Features.Restaurants.Dtos;

public sealed record RestaurantOfferDto(
    string Id,
    string Title,
    string Details,
    decimal? DiscountPercent,
    DateTime? ExpiresAt);