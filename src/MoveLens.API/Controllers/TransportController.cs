using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Transport;
using MoveLens.Application.Features.Transport.Commands.Governorate;
using MoveLens.Application.Features.Transport.Commands.Route.CreateTransportRoute;
using MoveLens.Application.Features.Transport.Commands.Route.UpdateRouteFare;
using MoveLens.Application.Features.Transport.Commands.Station;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Application.Features.Transport.Queries.GetGovernorates;
using MoveLens.Application.Features.Transport.Queries.PlanTrip;
using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Api.Controllers;

[ApiController]
[Route("api/transport")]
[Produces("application/json")]
public sealed class TransportController(ISender sender) : ControllerBase
{
    [HttpGet("governorates")]
    public async Task<IActionResult> GetGovernorates(CancellationToken ct)
    {
        var result = await sender.Send(new GetGovernoratesQuery(), ct);
        return result.ToActionResult(list =>
            Ok(ApiResponse<List<GovernorateDto>>.SuccessResponse(list)));
    }

    [HttpGet("stations")]
    [Authorize]
    public async Task<IActionResult> GetStations(
        [FromQuery] Guid governorateId, CancellationToken ct)
    {
        var result = await sender.Send(new GetStationsQuery(governorateId), ct);
        return result.ToActionResult(list =>
            Ok(ApiResponse<List<StationDto>>.SuccessResponse(list)));
    }

    [HttpPost("plan")]
    [Authorize]
    public async Task<IActionResult> PlanTrip(
        [FromBody] PlanTripRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new PlanTripQuery(
                request.FromStationId,
                request.ToStationId,
                request.Preference), ct);

        return result.ToActionResult(plan =>
            Ok(ApiResponse<TripPlanDto>.SuccessResponse(plan)));
    }
  
}


