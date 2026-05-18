using MoveLens.Domain.Entertainment.Enums;

namespace MoveLens.API.Requests.Entertainment
{
    public sealed record CreatePlaceRequest(
        Guid GovernorateId,
        string Name,
        string Description,
        PlaceCategory Category,
        string? Address,
        List<OutingMood> Moods,
        List<string> PhotoUrls);
}
