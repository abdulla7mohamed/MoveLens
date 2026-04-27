using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Errors;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlaceById
{
    public sealed class GetPlaceByIdQueryHandler(IPlaceRepository repo)
        : IRequestHandler<GetPlaceByIdQuery, Result<PlaceDto>>
    {
        public async Task<Result<PlaceDto>> Handle(
            GetPlaceByIdQuery query, CancellationToken ct)
        {
            var place = await repo.GetByIdAsync(query.Id, ct);
            if (place is null)
                return PlaceErrors.NotFound(query.Id);

            return new PlaceDto(
                Id: place.Id,
                GovernorateId: place.GovernorateId,
                Name: place.Name,
                Description: place.Description,
                Category: place.Category,
                CategoryName: place.Category.ToString(),
                Latitude: place.Latitude,
                Longitude: place.Longitude,
                Address: place.Address,
                AverageRating: Math.Round(place.AverageRating, 1),
                RatingCount: place.RatingCount,
                PhotoUrls: place.PhotoUrls,
                Moods: place.Moods.Select(m => m.ToString()).ToList());
        }
    }
}
