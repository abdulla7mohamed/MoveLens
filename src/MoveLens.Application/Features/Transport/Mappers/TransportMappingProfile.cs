using AutoMapper;
using MoveLens.Domain.Transport.Entities;
using MoveLens.Application.Features.Transport.Dtos;

namespace MoveLens.Application.Features.Transport.Mappers;

public sealed class TransportMappingProfile : Profile
{
    public TransportMappingProfile()
    {
        CreateMap<Governorate, UpdateGovernorateDto>();
        CreateMap<Station, UpdateStationDto>();
        CreateMap<TransportRoute, UpdateRouteDto>();
    }
}
