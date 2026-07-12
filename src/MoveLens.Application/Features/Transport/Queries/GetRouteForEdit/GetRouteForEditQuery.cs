using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Transport.Dtos;

namespace MoveLens.Application.Features.Transport.Queries.GetRouteForEdit;

public sealed record GetRouteForEditQuery(Guid Id) : IRequest<Result<UpdateRouteDto>>;
