using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Domain.Entertainment.Errors;

namespace MoveLens.Application.Features.Entertainment.Commands.RatePlace
{
    public sealed class RatePlaceCommandHandler(
        IPlaceRepository repo,
        IUser currentUser,
        ILogger<RatePlaceCommandHandler> logger)
        : IRequestHandler<RatePlaceCommand, Result<Updated>>
    {
        public async Task<Result<Updated>> Handle(
            RatePlaceCommand command, CancellationToken ct)
        {
            if (!Guid.TryParse(currentUser.Id, out var userId))
                return Error.Unauthorized("Auth.Unauthorized", "User is not authenticated.");

            var place = await repo.GetByIdAsync(command.PlaceId, ct);
            if (place is null)
                return PlaceErrors.NotFound(command.PlaceId);

            if (await repo.HasUserRatedAsync(command.PlaceId, userId, ct))
                return PlaceErrors.AlreadyRated;

            var result = place.AddRating(command.Rating);
            if (result.IsError) return result.Errors;

            await repo.UpdateAsync(place, ct);

            var rating = new PlaceRating(
                Guid.NewGuid(), command.PlaceId,
                userId, command.Rating, command.Review);

            await repo.AddRatingAsync(rating, ct);

            logger.LogInformation(
                "Place {PlaceId} rated {Rating} by user {UserId}",
                command.PlaceId, command.Rating, userId);

            return Result.Updated;
        }
    }
}
