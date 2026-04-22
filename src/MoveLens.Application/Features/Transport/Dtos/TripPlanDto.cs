using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Application.Features.Transport.Dtos;

public sealed record TripPlanDto(
    Guid FromStationId,
    string FromStationName,
    Guid ToStationId,
    string ToStationName,
    RoutePreference Preference,
    List<TripStepDto> Steps,
    int TotalDurationMinutes,
    decimal TotalFareEgp,
    int TotalTransfers,
    string Polyline = "");
