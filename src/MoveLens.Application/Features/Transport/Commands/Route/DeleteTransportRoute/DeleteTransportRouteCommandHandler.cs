using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;

namespace MoveLens.Application.Features.Transport.Commands.Route.DeleteTransportRoute;

public sealed class DeleteTransportRouteCommandHandler(
    ITransportRouteRepository repo,
    ILogger<DeleteTransportRouteCommandHandler> logger)
    : IRequestHandler<DeleteTransportRouteCommand, Result<Deleted>>
{
    public async Task<Result<Deleted>> Handle(
        DeleteTransportRouteCommand command, CancellationToken ct)
    {
        var route = await repo.GetByIdAsync(command.Id, ct);
        if (route is null)
            return TransportErrors.Route.NotFound(command.Id);

        route.Deactivate();
        await repo.UpdateAsync(route, ct);

        logger.LogInformation("TransportRoute {Id} deactivated (soft-deleted)", command.Id);
        return Result.Deleted;
    }
}
