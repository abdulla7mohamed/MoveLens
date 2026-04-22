using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Application.Features.Transport.Dtos;

public sealed record TripStepDto(
    int StepNumber,
     int WaitingTimeMinutes,
    TransportType TransportType,
    string TransportTypeName,
    string RouteName,
    string BoardingPoint,
    string DropOffPoint,
    int DurationMinutes,
    decimal FareEgp);