using MoveLens.Domain.Transport.Enums;

namespace MoveLens.API.Requests.Transport
{
    public sealed record PlanTripRequest(
        Guid FromStationId,
        Guid ToStationId,
        RoutePreference Preference);
}
