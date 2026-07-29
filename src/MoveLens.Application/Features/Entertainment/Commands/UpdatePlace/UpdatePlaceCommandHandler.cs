using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Errors;

namespace MoveLens.Application.Features.Entertainment.Commands.UpdatePlace;

public sealed class UpdatePlaceCommandHandler(
    IPlaceRepository placeRepository,
    ILogger<UpdatePlaceCommandHandler> logger)
    : IRequestHandler<UpdatePlaceCommand, Result<Updated>>
{
    public async Task<Result<Updated>> Handle(UpdatePlaceCommand request, CancellationToken cancellationToken)
    {
        var place = await placeRepository.GetByIdAsync(request.Id, cancellationToken);
        if (place is null)
            return PlaceErrors.NotFound(request.Id);

        var updateResult = place.Update(
            request.Name,
            request.Description,
            request.Category,
            request.Address,
            request.Moods,
            request.PhotoUrls,
            request.EntryFeeEgp,
            request.DiscountPercent,
            request.AvailableDays,
            request.Tags,
            request.Facilities,
            request.OpeningHours,
            request.PhoneNumber);

        if (!updateResult.IsSuccess)
            return updateResult;

        await placeRepository.UpdateAsync(place, cancellationToken);

        logger.LogInformation("Place {PlaceId} updated successfully", place.Id);
        return Result.Updated;
    }
}
