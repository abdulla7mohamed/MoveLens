using MediatR;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Errors;

namespace MoveLens.Application.Features.Restaurants.Queries.GetById
{
    public sealed class GetRestaurantByIdQueryHandler(IRestaurantRepository repo)
        : IRequestHandler<GetRestaurantByIdQuery, Result<RestaurantDto>>
    {
        public async Task<Result<RestaurantDto>> Handle(
            GetRestaurantByIdQuery query, CancellationToken ct)
        {
            var restaurant = await repo.GetByIdAsync(query.Id, ct);
            if (restaurant is null)
                return RestaurantErrors.NotFound(query.Id);

            var now = DateTime.UtcNow;

            var activeOffers = restaurant.Offers
                .Where(o => o.ExpiresAt == null || o.ExpiresAt > now)
                .Select(o => new RestaurantOfferDto(
                    o.Id, o.Title, o.Details,
                    o.DiscountPercent, o.ExpiresAt))
                .ToList();

            return new RestaurantDto(
                Id: restaurant.Id,
                GovernorateId: restaurant.GovernorateId,
                Name: restaurant.Name,
                Description: restaurant.Description,
                PhoneNumber: restaurant.PhoneNumber,
                Address: restaurant.Address,
                OpeningHours: restaurant.OpeningHours,
                AverageRating: Math.Round(restaurant.AverageRating, 1),
                RatingCount: restaurant.RatingCount,
                PhotoUrls: restaurant.PhotoUrls,
                Offers: activeOffers);
        }
    }
}
