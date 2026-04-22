using MediatR;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Application.Features.Transport.Queries.GetGovernorates;
using MoveLens.Domain.Common.Results;


public sealed record GetStationsQuery(Guid GovernorateId)
    : IRequest<Result<List<StationDto>>>;
