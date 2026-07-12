using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Transport.Dtos;

namespace MoveLens.Application.Features.Transport.Queries.GetStationForEdit;

public sealed record GetStationForEditQuery(Guid Id) : IRequest<Result<UpdateStationDto>>;
