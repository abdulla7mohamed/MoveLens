using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
using AutoMapper;

namespace MoveLens.Application.Features.Transport.Queries.GetStationForEdit;

public sealed class GetStationForEditQueryHandler(
    IStationRepository stationRepository,
    IMapper mapper)
    : IRequestHandler<GetStationForEditQuery, Result<UpdateStationDto>>
{
    public async Task<Result<UpdateStationDto>> Handle(GetStationForEditQuery request, CancellationToken cancellationToken)
    {
        var station = await stationRepository.GetByIdAsync(request.Id, cancellationToken);
        if (station is null)
            return TransportErrors.Station.NotFound(request.Id);

        return mapper.Map<UpdateStationDto>(station);
    }
}
