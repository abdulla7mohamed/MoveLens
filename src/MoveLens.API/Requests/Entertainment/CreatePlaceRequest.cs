using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Users.Enums;

namespace MoveLens.API.Requests.Entertainment
{
    public sealed record CreatePlaceRequest(
        Guid GovernorateId,
        string Name,
        string Description,
        PlaceCategory Category,
        double Latitude,
        double Longitude,
        string? Address,
        List<OutingMood> Moods,
        List<string> PhotoUrls);
}
