using MediatR;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Entertainment.Commands.RatePlace
{
    public sealed record RatePlaceCommand(
        Guid PlaceId,
        double Rating,
        string? Review
    ) : IRequest<Result<Updated>>;
}
