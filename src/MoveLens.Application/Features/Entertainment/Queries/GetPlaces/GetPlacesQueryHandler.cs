using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;



namespace MoveLens.Application.Features.Entertainment.Queries.GetPlaces;

public sealed class GetPlacesQueryHandler(IPlaceRepository repo)
    : IRequestHandler<GetPlacesQuery, Result<List<PlaceSummaryDto>>>
{
    public async Task<Result<List<PlaceSummaryDto>>> Handle(
        GetPlacesQuery query, CancellationToken ct)
    {
        var places = await repo.GetByCategoryAsync(
            query.GovernorateId, query.Category, ct);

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
