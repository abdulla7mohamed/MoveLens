using MediatR;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Application.Features.Transport.Services;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;

namespace MoveLens.Application.Features.Transport.Commands.Route.UpdateRouteFare
{
    public sealed class UpdateRouteFareCommandHandler(
        ITransportRouteRepository routeRepo,
        ITransportCacheService cacheService)
        : IRequestHandler<UpdateRouteFareCommand, Result<Updated>>
    {
        public async Task<Result<Updated>> Handle(
            UpdateRouteFareCommand command, CancellationToken ct)
        {
            var route = await routeRepo.GetByIdAsync(command.RouteId, ct);
            if (route is null)
                return TransportErrors.Route.NotFound(command.RouteId);

            var result = route.UpdateFare(command.NewFareEgp);
            if (result.IsError) return result.Errors;

            await routeRepo.UpdateAsync(route, ct);
            cacheService.InvalidateAll();
            return Result.Updated;
        }
    }
}