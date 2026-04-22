using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Transport.Commands.Route.CreateTransportRoute
{
    public sealed record CreateTransportRouteCommand(
        Guid FromStationId,
        Guid ToStationId,
        TransportType TransportType,
        string Name,
        int DurationMinutes,
        decimal OfficialFareEgp,
        int WaitingTimeMinutes
    ) : IRequest<Result<Guid>>;
}
