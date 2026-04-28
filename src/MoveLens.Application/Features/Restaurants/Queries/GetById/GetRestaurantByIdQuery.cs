using MediatR;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Restaurants.Queries.GetById
{
    public sealed record GetRestaurantByIdQuery(
       Guid Id,
       double? UserLat = null,
       double? UserLng = null
   ) : IRequest<Result<RestaurantDto>>;
}
