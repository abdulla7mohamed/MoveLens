using MediatR;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Restaurants.Commands.RateRestaurant
{


    public sealed record RateRestaurantCommand(
        Guid RestaurantId,
        double Rating,
        string? Review
    ) : IRequest<Result<Updated>>;
}
