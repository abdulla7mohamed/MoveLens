using MediatR;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;


namespace MoveLens.Application.Features.Restaurants.Queries.GetNearby;

public sealed class GetNearbyRestaurantsQueryHandler(IRestaurantRepository repo)
    : IRequestHandler<GetNearbyRestaurantsQuery, Result<List<RestaurantSummaryDto>>>
{
    public async Task<Result<List<RestaurantSummaryDto>>> Handle(
        GetNearbyRestaurantsQuery query, CancellationToken ct)
    {
        var restaurants = await repo.GetNearbyAsync(
            query.GovernorateId,
            query.UserLat, query.UserLng,
            query.RadiusKm, ct);

        var now = DateTime.UtcNow;

        return restaurants
            .Select(r => new RestaurantSummaryDto(
                Id: r.Id,
                Name: r.Name,
                AverageRating: Math.Round(r.AverageRating, 1),
                CoverPhotoUrl: r.PhotoUrls.FirstOrDefault(),
                Address: r.Address,
                OpeningHours: r.OpeningHours,
                DistanceKm: Math.Round(
                    CalculateDistance(query.UserLat, query.UserLng, r.Latitude, r.Longitude), 2),
                HasActiveOffers: r.Offers.Any(o => o.ExpiresAt == null || o.ExpiresAt > now)))
            .OrderBy(r => r.DistanceKm)
            .ToList();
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
