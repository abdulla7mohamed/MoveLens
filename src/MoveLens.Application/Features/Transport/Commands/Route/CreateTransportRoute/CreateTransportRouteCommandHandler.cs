using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Application.Features.Transport.Services;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Entities;
using MoveLens.Domain.Transport.Errors;

namespace MoveLens.Application.Features.Transport.Commands.Route.CreateTransportRoute
{
    public sealed class CreateTransportRouteCommandHandler(
        IStationRepository stationRepo,
        ITransportRouteRepository routeRepo,
        ITransportCacheService cacheService,
        ILogger<CreateTransportRouteCommandHandler> logger)
        : IRequestHandler<CreateTransportRouteCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(
            CreateTransportRouteCommand command, CancellationToken ct)
        {
            if (await stationRepo.GetByIdAsync(command.FromStationId, ct) is null)
                return TransportErrors.Station.NotFound(command.FromStationId);

            if (await stationRepo.GetByIdAsync(command.ToStationId, ct) is null)
                return TransportErrors.Station.NotFound(command.ToStationId);

            var result = TransportRoute.Create(
                command.FromStationId, command.ToStationId,
                command.TransportType, command.Name,
                command.DurationMinutes, command.OfficialFareEgp,
                command.WaitingTimeMinutes);

            if (result.IsError) return result.Errors;

            await routeRepo.AddAsync(result.Value, ct);
            cacheService.InvalidateAll();
            logger.LogInformation("Route created: {Name}", command.Name);
            return result.Value.Id;
        }
    }
}
