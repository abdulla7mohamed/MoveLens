using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Entertainment;
using MoveLens.Application.Features.Entertainment.Commands.RatePlace;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Application.Features.Entertainment.Queries.GetPlaceDetail;
using MoveLens.Application.Features.Entertainment.Queries.GetPlaces;
using MoveLens.Application.Features.Entertainment.Queries.GetPlacesByCategory;
using MoveLens.Application.Features.Entertainment.Queries.GetPlacesByMood;
using MoveLens.Domain.Entertainment.Enums;

namespace MoveLens.API.Controllers.Public;



[Authorize]
[ApiController]
[Route("api/entertainment")]
[Produces("application/json")]
public sealed class EntertainmentController(ISender sender) : ControllerBase
{

    [HttpGet("places/by-mood")]
    public async Task<IActionResult> GetByMood(
        [FromQuery] Guid governorateId,
        [FromQuery] OutingMood mood,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetPlacesByMoodQuery(governorateId, mood), ct);

        return result.ToActionResult(data =>
            Ok(ApiResponse<PlacesByMoodDto>.SuccessResponse(data)));
    }

    [HttpGet("places/by-category")]
    public async Task<IActionResult> GetByCategory(
        [FromQuery] Guid governorateId,
        [FromQuery] PlaceCategory? category,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetPlacesByCategoryQuery(governorateId, category), ct);

        return result.ToActionResult(data =>
            Ok(ApiResponse<PlacesByCategoryDto>.SuccessResponse(data)));
    }

    [HttpGet("places/{id:guid}")]
    public async Task<IActionResult> GetPlaceDetail(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new GetPlaceDetailQuery(id), ct);

        return result.ToActionResult(data =>
            Ok(ApiResponse<PlaceDetailDto>.SuccessResponse(data)));
    }

    [HttpPost("places/{id:guid}/rate")]
    public async Task<IActionResult> RatePlace(
        Guid id,
        [FromBody] RatePlaceRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new Application.Features.Entertainment.Commands.RatePlace
                .RatePlaceCommand(id, request.Rating, request.Review), ct);

        return result.ToActionResult(_ =>
            Ok(ApiResponse<object>.SuccessResponse(
                new { }, "Rating submitted successfully.")));
    }
}

