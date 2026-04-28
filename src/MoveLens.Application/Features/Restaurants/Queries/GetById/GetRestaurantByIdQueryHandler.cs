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

            double? distance = null;
            if (query.UserLat.HasValue && query.UserLng.HasValue)
                distance = Math.Round(
                    CalculateDistance(
                        query.UserLat.Value, query.UserLng.Value,
                        restaurant.Latitude, restaurant.Longitude), 2);

          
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
                Latitude: restaurant.Latitude,
                Longitude: restaurant.Longitude,
                Address: restaurant.Address,
                OpeningHours: restaurant.OpeningHours,
                AverageRating: Math.Round(restaurant.AverageRating, 1),
                RatingCount: restaurant.RatingCount,
                PhotoUrls: restaurant.PhotoUrls,
                Offers: activeOffers,
                DistanceKm: distance);
        }

        private static double CalculateDistance(
            double lat1, double lng1, double lat2, double lng2)
        {
            const double R = 6371;
            var dLat = ToRad(lat2 - lat1);
            var dLng = ToRad(lng2 - lng1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                  + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2))
                  * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        private static double ToRad(double deg) => deg * Math.PI / 180;
    }
}
