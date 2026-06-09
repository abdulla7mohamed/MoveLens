    using MediatR;
    using MoveLens.Application.Features.Entertainment.Dtos;
    using MoveLens.Domain.Common.Results;
    using MoveLens.Domain.Entertainment.Enums;
    using System;
    using System.Collections.Generic;
    using System.Text;

    namespace MoveLens.Application.Features.Entertainment.Queries.GetPlacesByCategory
    {
        public sealed record GetPlacesByCategoryQuery(
            Guid GovernorateId,
            PlaceCategory? Category = null   
        ) : IRequest<Result<PlacesByCategoryDto>>;
    }
