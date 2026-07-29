using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.Application.Features.Ai.Dtos;
using MoveLens.Application.Features.AI.Queries.GetAiPlaces;
using MoveLens.Application.Features.AI.Queries.GetAiRoute;
using MoveLens.Application.Features.AI.Queries.GetAiTripPlan;

namespace MoveLens.API.Controllers.Public;

[Authorize]
[ApiController]
[Route("api/ai")]
[Produces("application/json")]
public sealed class AiController(ISender sender) : ControllerBase
{

    [HttpPost("trip-plan")]
    public async Task<IActionResult> GetTripPlan(
        [FromBody] AiTripPlanRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetAiTripPlanQuery(request.City, request.Budget, request.Mood), ct);

        return result.ToActionResult(data =>
            Ok(ApiResponse<AiTripPlanResponse>.SuccessResponse(data)));
    }


    [HttpGet("places/{city}")]
    public async Task<IActionResult> GetPlaces(
        string city,
        [FromQuery] string? placeType, 
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetAiPlacesQuery(city, placeType), ct);

        return result.ToActionResult(data =>
            Ok(ApiResponse<List<AiPlaceDto>>.SuccessResponse(data)));
    }


    [HttpPost("routes")]
    public async Task<IActionResult> GetRoute(
        [FromBody] AiRouteRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetAiRouteQuery(request.From, request.To), ct);

        return result.ToActionResult(data =>
            Ok(ApiResponse<AiRouteResponse>.SuccessResponse(data)));
    }
}