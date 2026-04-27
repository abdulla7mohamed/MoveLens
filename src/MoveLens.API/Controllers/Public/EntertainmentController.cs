using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Entertainment;
using MoveLens.Application.Features.Entertainment.Commands.CreatePlace;
using MoveLens.Application.Features.Entertainment.Commands.RatePlace;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Application.Features.Entertainment.Queries.GetPlaceById;
using MoveLens.Application.Features.Entertainment.Queries.GetPlaces;
using MoveLens.Application.Features.Entertainment.Queries.GetPlacesByMood;
using MoveLens.Domain.Entertainment.Enums;

namespace MoveLens.API.Controllers.Public;



[Authorize]
[ApiController]
[Route("api/entertainment")]
[Produces("application/json")]
public sealed class EntertainmentController(ISender sender) : ControllerBase
{
   
    [HttpGet("places")]
    public async Task<IActionResult> GetPlaces(
        [FromQuery] Guid governorateId,
        [FromQuery] PlaceCategory? category,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetPlacesQuery(governorateId, category), ct);

        return result.ToActionResult(list =>
            Ok(ApiResponse<List<PlaceSummaryDto>>.SuccessResponse(list)));
    }

    [HttpGet("places/mood")]
    public async Task<IActionResult> GetPlacesByMood(
        [FromQuery] Guid governorateId,
        [FromQuery] OutingMood mood,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetPlacesByMoodQuery(governorateId, mood), ct);

        return result.ToActionResult(list =>
            Ok(ApiResponse<List<PlaceSummaryDto>>.SuccessResponse(list)));
    }

    [HttpGet("places/{id:guid}")]
    public async Task<IActionResult> GetPlaceById(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new GetPlaceByIdQuery(id), ct);
        return result.ToActionResult(place =>
            Ok(ApiResponse<PlaceDto>.SuccessResponse(place)));
    }

    [HttpPost("places/{id:guid}/rate")]
    public async Task<IActionResult> RatePlace(
        Guid id,
        [FromBody] RatePlaceRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new RatePlaceCommand(id, request.Rating, request.Review), ct);

        return result.ToActionResult(_ =>
            Ok(ApiResponse<object>.SuccessResponse(
                new { }, "Rating submitted successfully.")));
    }
}

