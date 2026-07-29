using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
using Microsoft.Extensions.Logging;

namespace MoveLens.Application.Features.Transport.Commands.Station;

public sealed class UpdateStationCommandHandler(
    IStationRepository stationRepository,
    ILogger<UpdateStationCommandHandler> logger)
    : IRequestHandler<UpdateStationCommand, Result<Updated>>
{
    public async Task<Result<Updated>> Handle(UpdateStationCommand request, CancellationToken cancellationToken)
    {
        var station = await stationRepository.GetByIdAsync(request.Id, cancellationToken);
        if (station is null)
            return TransportErrors.Station.NotFound(request.Id);

        var updateResult = station.Update(request.Name);
        if (!updateResult.IsSuccess)
            return updateResult;

        await stationRepository.UpdateAsync(station, cancellationToken);
        logger.LogInformation("Station {Id} updated successfully", station.Id);

        return Result.Updated;
    }
}
