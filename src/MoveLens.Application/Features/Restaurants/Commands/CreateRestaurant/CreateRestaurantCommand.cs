using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Restaurants.Commands.CreateRestaurant;

public sealed record CreateRestaurantCommand(
    Guid GovernorateId,
    string Name,
    string Description,
    string PhoneNumber,
    string? Address,
    string? OpeningHours,
    List<string> PhotoUrls
) : IRequest<Result<Guid>>;
