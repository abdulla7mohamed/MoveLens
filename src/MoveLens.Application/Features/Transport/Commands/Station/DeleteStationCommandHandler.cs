using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;

namespace MoveLens.Application.Features.Transport.Commands.Station;

public sealed class DeleteStationCommandHandler(
    IStationRepository repo,
    ILogger<DeleteStationCommandHandler> logger)
    : IRequestHandler<DeleteStationCommand, Result<Deleted>>
{
    public async Task<Result<Deleted>> Handle(
        DeleteStationCommand command, CancellationToken ct)
    {
        var station = await repo.GetByIdAsync(command.Id, ct);
        if (station is null)
            return TransportErrors.Station.NotFound(command.Id);

        station.Deactivate();
        await repo.UpdateAsync(station, ct);

        logger.LogInformation("Station {Id} deactivated (soft-deleted)", command.Id);
        return Result.Deleted;
    }
}
