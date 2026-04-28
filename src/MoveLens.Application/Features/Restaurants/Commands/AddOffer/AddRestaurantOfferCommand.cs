using MediatR;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Restaurants.Commands.AddOffer
{
    public sealed record AddRestaurantOfferCommand(
        Guid RestaurantId,
        string Title,
        string Details,
        decimal? DiscountPercent,
        DateTime? ExpiresAt
    ) : IRequest<Result<Updated>>;
}
