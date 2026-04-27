using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlaceById
{

    public sealed record GetPlaceByIdQuery(Guid Id) : IRequest<Result<PlaceDto>>;
}
