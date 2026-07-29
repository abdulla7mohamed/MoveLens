using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Restaurants.Dtos;

namespace MoveLens.Application.Features.Restaurants.Queries.GetRestaurantForEdit;

public sealed record GetRestaurantForEditQuery(Guid Id) : IRequest<Result<UpdateRestaurantDto>>;
