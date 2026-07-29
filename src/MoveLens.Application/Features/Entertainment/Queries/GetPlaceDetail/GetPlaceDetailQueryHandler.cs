using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Errors;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlaceDetail;

public sealed class GetPlaceDetailQueryHandler(IPlaceRepository repo)
    : IRequestHandler<GetPlaceDetailQuery, Result<PlaceDetailDto>>
{
    public async Task<Result<PlaceDetailDto>> Handle(
        GetPlaceDetailQuery query, CancellationToken ct)
    {
        var place = await repo.GetByIdAsync(query.PlaceId, ct);
        if (place is null)
            return PlaceErrors.NotFound(query.PlaceId);

        return new PlaceDetailDto(
            Id: place.Id,
            Name: place.Name,
            Description: place.Description,
            CategoryName: place.Category.ToString(),
            Address: place.Address,
            PhoneNumber: place.PhoneNumber,
            OpeningHours: place.OpeningHours,
            IsOpenNow: IsOpenNow(place.OpeningHours),
            EntryFeeEgp: place.EntryFeeEgp,
            DiscountPercent: place.DiscountPercent,
            AverageRating: Math.Round(place.AverageRating, 1),
            RatingCount: place.RatingCount,
            VisitorsCount: place.VisitorsCount,
            AvailableDays: place.AvailableDays,
            Tags: place.Tags,
            Facilities: place.Facilities,
            PhotoUrls: place.PhotoUrls,
            Moods: place.Moods.Select(m => m.ToString()).ToList());
    }

    private static bool IsOpenNow(string? openingHours)
    {
        if (string.IsNullOrWhiteSpace(openingHours)) return true;
        try
        {
            var parts = openingHours.Split('-');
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