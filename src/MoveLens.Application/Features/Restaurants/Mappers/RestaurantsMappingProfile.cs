using AutoMapper;
using MoveLens.Domain.Restaurants.Entities;
using MoveLens.Application.Features.Restaurants.Dtos;

namespace MoveLens.Application.Features.Restaurants.Mappers;

public sealed class RestaurantsMappingProfile : Profile
{
    public RestaurantsMappingProfile()
    {
        CreateMap<Restaurant, UpdateRestaurantDto>();
    }
}
