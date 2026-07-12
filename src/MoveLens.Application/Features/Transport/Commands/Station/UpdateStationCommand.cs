using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Transport.Commands.Station;

public sealed record UpdateStationCommand(Guid Id, string Name) : IRequest<Result<Updated>>;
