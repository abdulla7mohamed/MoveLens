using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
using Microsoft.Extensions.Logging;

namespace MoveLens.Application.Features.Transport.Commands.Route;

public sealed class UpdateRouteCommandHandler(
    ITransportRouteRepository routeRepository,
    ILogger<UpdateRouteCommandHandler> logger)
    : IRequestHandler<UpdateRouteCommand, Result<Updated>>
{
    public async Task<Result<Updated>> Handle(UpdateRouteCommand request, CancellationToken cancellationToken)
    {
        var route = await routeRepository.GetByIdAsync(request.Id, cancellationToken);
        if (route is null)
            return TransportErrors.Route.NotFound(request.Id);

        var updateResult = route.Update(
            request.TransportType,
            request.Name,
            request.DurationMinutes,
            request.OfficialFareEgp,
            request.WaitingTimeMinutes);

        if (!updateResult.IsSuccess)
            return updateResult;

        await routeRepository.UpdateAsync(route, cancellationToken);
        logger.LogInformation("Route {Id} updated successfully", route.Id);

        return Result.Updated;
    }
}
