using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Errors;

namespace MoveLens.Application.Features.Entertainment.Commands.DeletePlace;

public sealed class DeletePlaceCommandHandler(
    IPlaceRepository repo,
    ILogger<DeletePlaceCommandHandler> logger)
    : IRequestHandler<DeletePlaceCommand, Result<Deleted>>
{
    public async Task<Result<Deleted>> Handle(
        DeletePlaceCommand command, CancellationToken ct)
    {
        var place = await repo.GetByIdAsync(command.Id, ct);
        if (place is null)
            return PlaceErrors.NotFound(command.Id);

        place.Deactivate();
        await repo.UpdateAsync(place, ct);

        logger.LogInformation("Place {Id} deactivated (soft-deleted)", command.Id);
        return Result.Deleted;
    }
}
