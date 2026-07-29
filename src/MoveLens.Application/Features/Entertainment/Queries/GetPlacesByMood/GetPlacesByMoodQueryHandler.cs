using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;


namespace MoveLens.Application.Features.Entertainment.Queries.GetPlacesByMood;

public sealed class GetPlacesByMoodQueryHandler(IPlaceRepository repo)
    : IRequestHandler<GetPlacesByMoodQuery, Result<PlacesByMoodDto>>
{
    public async Task<Result<PlacesByMoodDto>> Handle(
        GetPlacesByMoodQuery query, CancellationToken ct)
    {
        var places = await repo.GetByMoodAsync(query.GovernorateId, query.Mood, ct);

        var cards = places
            .OrderByDescending(p => p.RatingCount) 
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

        return new PlacesByMoodDto(
            MoodName: query.Mood.ToString(),
            TotalCount: cards.Count,
            Places: cards);
    }
}
