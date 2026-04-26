using MediatR;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
namespace MoveLens.Application.Features.Transport.Queries.GetStations;

public sealed class GetStationsQueryHandler(
    IGovernorateRepository governorateRepo,
    IStationRepository stationRepo)
    : IRequestHandler<GetStationsQuery, Result<List<StationDto>>>
{
    public async Task<Result<List<StationDto>>> Handle(
        GetStationsQuery query, CancellationToken ct)
    {
        var gov = await governorateRepo.GetByIdAsync(query.GovernorateId, ct);
        if (gov is null)
            return TransportErrors.Governorate.NotFound(query.GovernorateId);

        var stations = await stationRepo.GetByGovernorateAsync(query.GovernorateId, ct);

        return stations
            .Select(s => new StationDto(
                Id: s.Id,
                GovernorateId: s.GovernorateId,
                GovernorateName: gov.Name,
                Name: s.Name,
                Latitude: s.Latitude,
                Longitude: s.Longitude))
            .ToList();
    }
}