namespace MoveLens.API.Requests.Transport;

public sealed record UpdateRouteRequest(
    MoveLens.Domain.Transport.Enums.TransportType TransportType,
    string Name,
    int DurationMinutes,
    decimal OfficialFareEgp,
    int WaitingTimeMinutes
);
