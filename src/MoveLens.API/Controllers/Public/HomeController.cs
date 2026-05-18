using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Application.Features.Home.Queries;

namespace MoveLens.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/home")]
[Produces("application/json")]
public sealed class HomeController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetHomeScreen(
        [FromQuery] Guid governorateId,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new GetHomeScreenQuery(governorateId), ct);

        return result.ToActionResult(data =>
            Ok(ApiResponse<HomeScreenDto>.SuccessResponse(data)));
    }
}






public sealed record RatePlaceRequest(double Rating, string? Review);
public sealed record RateRestaurantRequest(double Rating, string? Review);
public sealed record SubmitReportRequest(
    string ViolationKey,
    Guid? FromStationId,
    Guid? ToStationId,
    string Description,
    string? VehicleInfo,
    List<string> AttachmentUrls);