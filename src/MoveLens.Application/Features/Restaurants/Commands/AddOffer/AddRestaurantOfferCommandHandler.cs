using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Errors;

namespace MoveLens.Application.Features.Restaurants.Commands.AddOffer
{
    public sealed class AddRestaurantOfferCommandHandler(
        IRestaurantRepository repo,
        ILogger<AddRestaurantOfferCommandHandler> logger)
        : IRequestHandler<AddRestaurantOfferCommand, Result<Updated>>
    {
        public async Task<Result<Updated>> Handle(
            AddRestaurantOfferCommand command, CancellationToken ct)
        {
            var restaurant = await repo.GetByIdAsync(command.RestaurantId, ct);
            if (restaurant is null)
                return RestaurantErrors.NotFound(command.RestaurantId);

            var result = restaurant.AddOffer(
                command.Title, command.Details,
                command.DiscountPercent, command.ExpiresAt);

            if (result.IsError) return result.Errors;

            await repo.UpdateAsync(restaurant, ct);

            logger.LogInformation(
                "Offer added to restaurant {Id}: {Title}",
                command.RestaurantId, command.Title);

            return Result.Updated;
        }
    }
}
