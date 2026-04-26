using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
using StationDomain = MoveLens.Domain.Transport.Entities.Station;

namespace MoveLens.Application.Features.Transport.Commands.Station
{
    public sealed class CreateStationCommandHandler(
        IGovernorateRepository governorateRepo,
        IStationRepository stationRepo,
        ITransportCacheService cacheService,
        ILogger<CreateStationCommandHandler> logger)
        : IRequestHandler<CreateStationCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(
            CreateStationCommand command, CancellationToken ct)
        {
            if (await governorateRepo.GetByIdAsync(command.GovernorateId, ct) is null)
                return TransportErrors.Governorate.NotFound(command.GovernorateId);

            if (await stationRepo.ExistsByNameAsync(command.GovernorateId, command.Name, ct))
                return TransportErrors.Station.AlreadyExists;

            var result = StationDomain.Create(
                command.GovernorateId, command.Name,
                command.Latitude, command.Longitude);

            if (result.IsError) return result.Errors;

            await stationRepo.AddAsync(result.Value, ct);

             cacheService.InvalidateAll();

            logger.LogInformation("Station created: {Name}", command.Name);
            return result.Value.Id;

        }
    }

}
