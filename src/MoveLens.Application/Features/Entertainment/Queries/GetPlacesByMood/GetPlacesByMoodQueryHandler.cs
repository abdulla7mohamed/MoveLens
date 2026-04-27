using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlacesByMood
{
    public sealed class GetPlacesByMoodQueryHandler(IPlaceRepository repo)
        : IRequestHandler<GetPlacesByMoodQuery, Result<List<PlaceSummaryDto>>>
    {
        public async Task<Result<List<PlaceSummaryDto>>> Handle(
            GetPlacesByMoodQuery query, CancellationToken ct)
        {
            var places = await repo.GetByMoodAsync(query.GovernorateId, query.Mood, ct);

            return places.Select(p => new PlaceSummaryDto(
                Id: p.Id,
                Name: p.Name,
                Category: p.Category,
                CategoryName: p.Category.ToString(),
                AverageRating: Math.Round(p.AverageRating, 1),
                CoverPhotoUrl: p.PhotoUrls.FirstOrDefault(),
                Address: p.Address))
                .ToList();
        }
    }
}
