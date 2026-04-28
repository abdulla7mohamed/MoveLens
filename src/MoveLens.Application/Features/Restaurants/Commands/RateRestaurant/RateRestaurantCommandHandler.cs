using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Entities;
using MoveLens.Domain.Restaurants.Errors;

namespace MoveLens.Application.Features.Restaurants.Commands.RateRestaurant
{
    public sealed class RateRestaurantCommandHandler(
        IRestaurantRepository repo,
        IUser currentUser,
        ILogger<RateRestaurantCommandHandler> logger)
        : IRequestHandler<RateRestaurantCommand, Result<Updated>>
    {
        public async Task<Result<Updated>> Handle(
            RateRestaurantCommand command, CancellationToken ct)
        {
            if (!Guid.TryParse(currentUser.Id, out var userId))
                return Error.Unauthorized("Auth.Unauthorized", "User is not authenticated.");

            var restaurant = await repo.GetByIdAsync(command.RestaurantId, ct);
            if (restaurant is null)
                return RestaurantErrors.NotFound(command.RestaurantId);

            if (await repo.HasUserRatedAsync(command.RestaurantId, userId, ct))
                return RestaurantErrors.AlreadyRated;

            var result = restaurant.AddRating(command.Rating);
            if (result.IsError) return result.Errors;

            await repo.UpdateAsync(restaurant, ct);

            await repo.AddRatingAsync(
                new RestaurantRating(
                    Guid.NewGuid(), command.RestaurantId,
                    userId, command.Rating, command.Review), ct);

            logger.LogInformation(
                "Restaurant {Id} rated {Rating} by user {UserId}",
                command.RestaurantId, command.Rating, userId);

            return Result.Updated;
        }
    }
}
