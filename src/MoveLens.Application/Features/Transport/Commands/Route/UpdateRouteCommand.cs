using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Transport.Commands.Route;

public sealed record UpdateRouteCommand(
    Guid Id,
    MoveLens.Domain.Transport.Enums.TransportType TransportType,
    string Name,
    int DurationMinutes,
    decimal OfficialFareEgp,
    int WaitingTimeMinutes
) : IRequest<Result<Updated>>;
