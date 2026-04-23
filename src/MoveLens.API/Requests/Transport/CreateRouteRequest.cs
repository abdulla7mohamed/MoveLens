using MoveLens.Domain.Transport.Enums;

namespace MoveLens.API.Requests.Transport
{
    public sealed record CreateRouteRequest(
        Guid FromStationId,
        Guid ToStationId,
        TransportType TransportType,
        string Name,
        int DurationMinutes,
        decimal OfficialFareEgp,
        int WaitingTimeMinutes);
}
