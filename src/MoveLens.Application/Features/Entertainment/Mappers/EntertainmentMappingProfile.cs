using AutoMapper;
using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Application.Features.Entertainment.Dtos;

namespace MoveLens.Application.Features.Entertainment.Mappers;

public sealed class EntertainmentMappingProfile : Profile
{
    public EntertainmentMappingProfile()
    {
        CreateMap<Place, UpdatePlaceDto>();
    }
}
