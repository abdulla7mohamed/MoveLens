using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Application.Features.Transport.Dtos;

public sealed record TransportRouteDto(
    Guid Id,
    Guid FromStationId,
    string FromStationName,
    Guid ToStationId,
    string ToStationName,
    TransportType TransportType,
    string TransportTypeName,
    string Name,
    int DurationMinutes,
    decimal OfficialFareEgp);
