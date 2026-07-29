using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlacesByCategory
{
    public sealed class GetPlacesByCategoryQueryHandler(IPlaceRepository repo)
        : IRequestHandler<GetPlacesByCategoryQuery, Result<PlacesByCategoryDto>>
    {
        public async Task<Result<PlacesByCategoryDto>> Handle(
            GetPlacesByCategoryQuery query, CancellationToken ct)
        {
            var places = await repo.GetByCategoryAsync(
                query.GovernorateId, query.Category, ct);

            var cards = places
                .OrderByDescending(p => p.AverageRating)
                .Select((p, i) => new PlaceCardDto(
                    Id: p.Id,
                    Name: p.Name,
                    CategoryName: p.Category.ToString(),
                    CoverPhotoUrl: p.PhotoUrls.FirstOrDefault(),
                    Address: p.Address,
                    EntryFeeEgp: p.EntryFeeEgp,
                    DiscountPercent: p.DiscountPercent,
                    HasDiscount: p.DiscountPercent.HasValue,
                    AverageRating: Math.Round(p.AverageRating, 1),
                    RatingCount: p.RatingCount,
                    VisitorsCount: p.VisitorsCount,
                    AvailableDays: p.AvailableDays,
                    IsMostPopular: i < 2,
                    IsActive: p.IsActive))
                .ToList();

            var categoryName = query.Category.HasValue
                ? query.Category.Value.ToString()
                : "All Places";

            return new PlacesByCategoryDto(
                CategoryName: categoryName,
                TotalCount: cards.Count,
                Places: cards);
        }
    }
}
