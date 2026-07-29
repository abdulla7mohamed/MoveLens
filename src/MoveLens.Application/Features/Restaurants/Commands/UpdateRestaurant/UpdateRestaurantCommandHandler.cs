using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Errors;

namespace MoveLens.Application.Features.Restaurants.Commands.UpdateRestaurant;

public sealed class UpdateRestaurantCommandHandler(
    IRestaurantRepository restaurantRepository,
    ILogger<UpdateRestaurantCommandHandler> logger)
    : IRequestHandler<UpdateRestaurantCommand, Result<Updated>>
{
    public async Task<Result<Updated>> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await restaurantRepository.GetByIdAsync(request.Id, cancellationToken);
        if (restaurant is null)
            return RestaurantErrors.NotFound(request.Id);

        var updateResult = restaurant.Update(
            request.Name,
            request.Description,
            request.PhoneNumber,
            request.Address,
            request.OpeningHours,
            request.PhotoUrls,
            request.Tags,
            request.Facilities);

        if (!updateResult.IsSuccess)
            return updateResult;

        await restaurantRepository.UpdateAsync(restaurant, cancellationToken);

        logger.LogInformation("Restaurant {RestaurantId} updated successfully", restaurant.Id);
        return Result.Updated;
    }
}
