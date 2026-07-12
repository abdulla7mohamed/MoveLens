using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Entertainment.Dtos;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlaceForEdit;

public sealed record GetPlaceForEditQuery(Guid Id) : IRequest<Result<UpdatePlaceDto>>;
