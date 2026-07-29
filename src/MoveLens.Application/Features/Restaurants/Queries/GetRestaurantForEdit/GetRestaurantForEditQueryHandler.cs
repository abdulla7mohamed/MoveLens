using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Errors;
using AutoMapper;

namespace MoveLens.Application.Features.Restaurants.Queries.GetRestaurantForEdit;

public sealed class GetRestaurantForEditQueryHandler(
    IRestaurantRepository restaurantRepository,
    IMapper mapper)
    : IRequestHandler<GetRestaurantForEditQuery, Result<UpdateRestaurantDto>>
{
    public async Task<Result<UpdateRestaurantDto>> Handle(GetRestaurantForEditQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await restaurantRepository.GetByIdAsync(request.Id, cancellationToken);
        if (restaurant is null)
            return RestaurantErrors.NotFound(request.Id);

        return mapper.Map<UpdateRestaurantDto>(restaurant);
    }
}
