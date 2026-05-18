using MediatR;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Transport.Queries.HowToGo;



public sealed record HowToGoQuery(
    Guid FromStationId,
    Guid ToStationId,
    string DestinationName,
    string DestinationType   
) : IRequest<Result<HowToGoDto>>;
