using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Entities;

// ══════════════════════════════════════════════════════════════════════════════
// POST /api/admin/restaurants  (Admin)
// ══════════════════════════════════════════════════════════════════════════════

namespace MoveLens.Application.Features.Restaurants.Commands.CreateRestaurant;

public sealed class CreateRestaurantCommandHandler(
    IRestaurantRepository repo,
    ILogger<CreateRestaurantCommandHandler> logger)
    : IRequestHandler<CreateRestaurantCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateRestaurantCommand command, CancellationToken ct)
    {
        var result = Restaurant.Create(
            command.GovernorateId,
            command.Name,
            command.Description,
            command.PhoneNumber,
            command.Latitude,
            command.Longitude,
            command.Address,
            command.OpeningHours,
            command.PhotoUrls);

        if (result.IsError) return result.Errors;

        await repo.AddAsync(result.Value, ct);

        logger.LogInformation("Restaurant created: {Name}", command.Name);
        return result.Value.Id;
    }
}
