using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Restaurants.Commands.UpdateRestaurant;

public sealed record UpdateRestaurantCommand(
    Guid Id,
    string Name,
    string Description,
    string PhoneNumber,
    string? Address,
    string? OpeningHours,
    List<string> PhotoUrls,
    List<string>? Tags = null,
    List<string>? Facilities = null
) : IRequest<Result<Updated>>;
