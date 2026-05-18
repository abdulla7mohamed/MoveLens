using MediatR;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Restaurants.Queries.GetById
{
    public sealed record GetRestaurantByIdQuery(
       Guid Id
   ) : IRequest<Result<RestaurantDto>>;
}
