using MediatR;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;


namespace MoveLens.Application.Features.Restaurants.Queries.GetByGovernorate;

public sealed class GetRestaurantsByGovernorateQueryHandler(IRestaurantRepository repo)
    : IRequestHandler<GetRestaurantsByGovernorateQuery, Result<List<RestaurantCardDto>>>
{
    public async Task<Result<List<RestaurantCardDto>>> Handle(
        GetRestaurantsByGovernorateQuery query, CancellationToken ct)
    {
        var restaurants = await repo.GetByGovernorateAsync(query.GovernorateId, ct);

        var now = DateTime.UtcNow;

        return restaurants
            .OrderByDescending(r => r.AverageRating)
            .Select(r =>
            {
                var offer = r.Offers
                    .Where(o => o.ExpiresAt == null || o.ExpiresAt > now)
                    .OrderByDescending(o => o.DiscountPercent)
                    .FirstOrDefault();

                bool isOpen = IsOpenNow(r.OpeningHours);

                return new RestaurantCardDto(
                    Id: r.Id,
                    Name: r.Name,
                    CoverPhotoUrl: r.PhotoUrls.FirstOrDefault(),
                    Address: r.Address,
                    OpeningHours: r.OpeningHours,
                    IsOpenNow: isOpen,
                    AverageRating: Math.Round(r.AverageRating, 1),
                    RatingCount: r.RatingCount,
                    DiscountPercent: offer is not null ? (int?)offer.DiscountPercent : null,
                    HasActiveOffers: offer is not null,
                    StatusLabel: isOpen ? "Open Now · Restaurant" : "Closed Now · Restaurant");
            })
            .ToList();
    }

    private static bool IsOpenNow(string? hours)
    {
        if (string.IsNullOrWhiteSpace(hours)) return true;
        try
        {
            var parts = hours.Split('-');
            if (parts.Length != 2) return true;
            var open = DateTime.Parse(parts[0].Trim());
            var close = DateTime.Parse(parts[1].Trim());
            var now = DateTime.Now.TimeOfDay;
            return now >= new TimeSpan(open.Hour, open.Minute, 0)
                && now <= new TimeSpan(close.Hour, close.Minute, 0);
        }
        catch { return true; }
    }
}
