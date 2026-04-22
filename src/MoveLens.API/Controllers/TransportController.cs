using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.Application.Features.Transport.Commands.Governorate;
using MoveLens.Application.Features.Transport.Commands.Route.CreateTransportRoute;
using MoveLens.Application.Features.Transport.Commands.Route.UpdateRouteFare;
using MoveLens.Application.Features.Transport.Commands.Station;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Application.Features.Transport.Queries.GetGovernorates;
using MoveLens.Application.Features.Transport.Queries.PlanTrip;
using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Api.Controllers;

// ── User Endpoints ────────────────────────────────────────────────────────────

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



    [Authorize(Roles = "Admin")]
    [HttpPost("governorates")]
    public async Task<IActionResult> CreateGovernorate(
        [FromBody] CreateGovernorateRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new CreateGovernorateCommand(request.Name), ct);
        return result.ToActionResult(id =>
            StatusCode(201, ApiResponse<object>.SuccessResponse(
                new { id }, "Governorate created successfully.")));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("stations")]
   
    public async Task<IActionResult> CreateStation(
        [FromBody] CreateStationRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new CreateStationCommand(
                request.GovernorateId,
                request.Name,
                request.Latitude,
                request.Longitude), ct);

        return result.ToActionResult(id =>
            StatusCode(201, ApiResponse<object>.SuccessResponse(
                new { id }, "Station created successfully.")));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("routes")]
    public async Task<IActionResult> CreateRoute(
        [FromBody] CreateRouteRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new CreateTransportRouteCommand(
                request.FromStationId,
                request.ToStationId,
                request.TransportType,
                request.Name,
                request.DurationMinutes,
                request.OfficialFareEgp,
                request.WaitingTimeMinutes), ct);

        return result.ToActionResult(id =>
            StatusCode(201, ApiResponse<object>.SuccessResponse(
                new { id }, "Route created successfully.")));
    }
    [Authorize(Roles = "Admin")]

    [HttpPatch("routes/{id:guid}/fare")]
    public async Task<IActionResult> UpdateFare(
        Guid id, [FromBody] UpdateFareRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new UpdateRouteFareCommand(id, request.NewFareEgp), ct);
        return result.ToActionResult(_ => NoContent());
    }
}


public sealed record PlanTripRequest(
    Guid FromStationId,
    Guid ToStationId,
    RoutePreference Preference);

public sealed record CreateGovernorateRequest(string Name);

public sealed record CreateStationRequest(
    Guid GovernorateId,
    string Name,
    double Latitude,
    double Longitude);

public sealed record CreateRouteRequest(
    Guid FromStationId,
    Guid ToStationId,
    TransportType TransportType,
    string Name,
    int DurationMinutes,
    decimal OfficialFareEgp,
    int WaitingTimeMinutes);

public sealed record UpdateFareRequest(decimal NewFareEgp);