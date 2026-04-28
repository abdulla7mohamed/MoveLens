using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Restaurants;
using MoveLens.Application.Features.Restaurants.Commands.RateRestaurant;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Application.Features.Restaurants.Queries.GetById;
using MoveLens.Application.Features.Restaurants.Queries.GetNearby;

namespace MoveLens.Api.Controllers;



[Authorize]
[ApiController]
[Route("api/restaurants")]
[Produces("application/json")]
public sealed class RestaurantsController(ISender sender) : ControllerBase
{
    
    [HttpGet("nearby")]
    public async Task<IActionResult> GetNearby(
        [FromQuery] Guid governorateId,
        [FromQuery] double lat,
        [FromQuery] double lng,
        [FromQuery] double radiusKm = 5.0,
        CancellationToken ct = default)
    {
        var result = await sender.Send(
            new GetNearbyRestaurantsQuery(governorateId, lat, lng, radiusKm), ct);

        return result.ToActionResult(list =>
            Ok(ApiResponse<List<RestaurantSummaryDto>>.SuccessResponse(list)));
    }

    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromQuery] double? lat,
        [FromQuery] double? lng,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetRestaurantByIdQuery(id, lat, lng), ct);

        return result.ToActionResult(restaurant =>
            Ok(ApiResponse<RestaurantDto>.SuccessResponse(restaurant)));
    }

    
    [HttpPost("{id:guid}/rate")]
    public async Task<IActionResult> Rate(
        Guid id,
        [FromBody] RateRestaurantRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new RateRestaurantCommand(id, request.Rating, request.Review), ct);

        return result.ToActionResult(_ =>
            Ok(ApiResponse<object>.SuccessResponse(
                new { }, "Rating submitted successfully.")));
    }
}




