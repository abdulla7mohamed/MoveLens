using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlaceDetail;

public sealed record GetPlaceDetailQuery(Guid PlaceId) : IRequest<Result<PlaceDetailDto>>;
