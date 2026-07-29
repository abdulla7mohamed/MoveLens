using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Restaurants.Commands.DeleteRestaurant;

public sealed record DeleteRestaurantCommand(Guid Id) : IRequest<Result<Deleted>>;
