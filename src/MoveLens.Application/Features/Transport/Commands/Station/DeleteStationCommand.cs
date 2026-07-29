using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Transport.Commands.Station;

public sealed record DeleteStationCommand(Guid Id) : IRequest<Result<Deleted>>;
