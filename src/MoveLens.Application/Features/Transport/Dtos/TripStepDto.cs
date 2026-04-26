using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Application.Features.Transport.Dtos;

public sealed record TripStepDto(
    int StepNumber,
    TransportType TransportType,
    string TransportTypeName,
    string RouteName,
    string BoardingPoint,
    string DropOffPoint,
    int DurationMinutes,
     int WaitingTimeMinutes,
    decimal FareEgp);