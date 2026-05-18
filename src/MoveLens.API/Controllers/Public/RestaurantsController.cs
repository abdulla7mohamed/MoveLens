using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Restaurants;
using MoveLens.Application.Features.Restaurants.Commands.RateRestaurant;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Application.Features.Restaurants.Queries.GetByGovernorate;
using MoveLens.Application.Features.Restaurants.Queries.GetById;
using MoveLens.Application.Features.Restaurants.Queries.GetDetail;

namespace MoveLens.Api.Controllers;



[Authorize]
[ApiController]
[Route("api/restaurants")]
[Produces("application/json")]
public sealed class RestaurantsController(ISender sender) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetByGovernorate(
        [FromQuery] Guid governorateId,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetRestaurantsByGovernorateQuery(governorateId), ct);

        return result.ToActionResult(list =>
            Ok(ApiResponse<List<RestaurantCardDto>>.SuccessResponse(list)));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDetail(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new GetRestaurantDetailQuery(id), ct);

        return result.ToActionResult(data =>
            Ok(ApiResponse<RestaurantDetailDto>.SuccessResponse(data)));
    }

    [HttpPost("{id:guid}/rate")]
    public async Task<IActionResult> Rate(
        Guid id,
        [FromBody] RateRestaurantRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new Application.Features.Restaurants.Commands.RateRestaurant
                .RateRestaurantCommand(id, request.Rating, request.Review), ct);

        return result.ToActionResult(_ =>
            Ok(ApiResponse<object>.SuccessResponse(
                new { }, "Rating submitted successfully.")));
    }
}




