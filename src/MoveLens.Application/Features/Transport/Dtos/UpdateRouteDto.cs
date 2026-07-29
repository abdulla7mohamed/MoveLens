namespace MoveLens.Application.Features.Transport.Dtos;

public sealed record UpdateRouteDto(
    MoveLens.Domain.Transport.Enums.TransportType TransportType,
    string Name,
    int DurationMinutes,
    decimal OfficialFareEgp,
    int WaitingTimeMinutes
);
