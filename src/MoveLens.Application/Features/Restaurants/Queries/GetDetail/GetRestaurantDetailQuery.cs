using MediatR;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Restaurants.Queries.GetDetail
{

    public sealed record GetRestaurantDetailQuery(Guid Id)
        : IRequest<Result<RestaurantDetailDto>>;

    public sealed class GetRestaurantDetailQueryHandler(IRestaurantRepository repo)
        : IRequestHandler<GetRestaurantDetailQuery, Result<RestaurantDetailDto>>
    {
        public async Task<Result<RestaurantDetailDto>> Handle(
            GetRestaurantDetailQuery query, CancellationToken ct)
        {
            var r = await repo.GetByIdAsync(query.Id, ct);
            if (r is null)
                return RestaurantErrors.NotFound(query.Id);

            var now = DateTime.UtcNow;
            bool isOpen = IsOpenNow(r.OpeningHours);
            var activeOffers = r.Offers
                .Where(o => o.ExpiresAt == null || o.ExpiresAt > now)
                .Select(o => new RestaurantOfferDto(
                    o.Id, o.Title, o.Details, o.DiscountPercent, o.ExpiresAt))
                .ToList();

            return new RestaurantDetailDto(
                Id: r.Id,
                GovernorateId: r.GovernorateId,
                Name: r.Name,
                Description: r.Description,
                PhoneNumber: r.PhoneNumber,
                Address: r.Address,
                OpeningHours: r.OpeningHours,
                IsOpenNow: isOpen,
                AverageRating: Math.Round(r.AverageRating, 1),
                RatingCount: r.RatingCount,
                PhotoUrls: r.PhotoUrls,
                Tags: r.Tags,
                Facilities: r.Facilities,
                ActiveOffers: activeOffers);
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
}
