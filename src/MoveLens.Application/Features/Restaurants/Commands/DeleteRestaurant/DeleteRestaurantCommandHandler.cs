using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Errors;

namespace MoveLens.Application.Features.Restaurants.Commands.DeleteRestaurant;

public sealed class DeleteRestaurantCommandHandler(
    IRestaurantRepository repo,
    ILogger<DeleteRestaurantCommandHandler> logger)
    : IRequestHandler<DeleteRestaurantCommand, Result<Deleted>>
{
    public async Task<Result<Deleted>> Handle(
        DeleteRestaurantCommand command, CancellationToken ct)
    {
        var restaurant = await repo.GetByIdAsync(command.Id, ct);
        if (restaurant is null)
            return RestaurantErrors.NotFound(command.Id);

        restaurant.Deactivate();
        await repo.UpdateAsync(restaurant, ct);

        logger.LogInformation("Restaurant {Id} deactivated (soft-deleted)", command.Id);
        return Result.Deleted;
    }
}
