using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Application.Features.Transport.Queries.HowToGo;

namespace MoveLens.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/how-to-go")]
[Produces("application/json")]
public sealed class HowToGoController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetHowToGo(
        [FromQuery] Guid fromStationId,
        [FromQuery] Guid toStationId,
        [FromQuery] string destinationName,
        [FromQuery] string destinationType,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new HowToGoQuery(
                fromStationId, toStationId,
                destinationName, destinationType), ct);

        return result.ToActionResult(data =>
            Ok(ApiResponse<HowToGoDto>.SuccessResponse(data)));
    }
}
