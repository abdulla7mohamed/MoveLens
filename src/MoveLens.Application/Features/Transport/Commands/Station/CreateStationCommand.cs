using MediatR;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Transport.Commands.Station
{
    public sealed record CreateStationCommand(
        Guid GovernorateId,
        string Name,
        double Latitude,
        double Longitude
    ) : IRequest<Result<Guid>>;

}
