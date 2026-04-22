using MediatR;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Transport.Commands.Route.UpdateRouteFare
{
    public sealed record UpdateRouteFareCommand(Guid RouteId, decimal NewFareEgp)
        : IRequest<Result<Updated>>;
}