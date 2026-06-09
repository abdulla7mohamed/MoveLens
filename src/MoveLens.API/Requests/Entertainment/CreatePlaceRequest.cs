using MoveLens.Domain.Entertainment.Enums;

namespace MoveLens.API.Requests.Entertainment
{
    public sealed record CreatePlaceRequest(
       Guid GovernorateId,
       string Name,
       string Description,
       PlaceCategory Category,
       string? Address,

       decimal EntryFeeEgp,
       int? DiscountPercent,

       string? OpeningHours,
       string? PhoneNumber,

       string? AvailableDays,

       List<string> Tags,
       List<string> Facilities,

       List<OutingMood> Moods,
       List<string> PhotoUrls
   );
}
