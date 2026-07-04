using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Transport.Commands.Route.DeleteTransportRoute;

public sealed record DeleteTransportRouteCommand(Guid Id) : IRequest<Result<Deleted>>;
