using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Transport.Commands.Station
{
    public sealed record CreateStationCommand(
        Guid GovernorateId,
        string Name
    ) : IRequest<Result<Guid>>;
}
