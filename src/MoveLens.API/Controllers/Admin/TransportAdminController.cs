using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Transport;
using MoveLens.Application.Features.Transport.Commands.Governorate;
using MoveLens.Application.Features.Transport.Commands.Route.CreateTransportRoute;
using MoveLens.Application.Features.Transport.Commands.Route.UpdateRouteFare;
using MoveLens.Application.Features.Transport.Commands.Station;

namespace MoveLens.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/transport")]
    [Produces("application/json")]

    public class TransportAdminController(ISender sender) : ControllerBase
    {

        [HttpPost("governorates")]
        public async Task<IActionResult> CreateGovernorate(
         [FromBody] CreateGovernorateRequest request, CancellationToken ct)
        {
            var result = await sender.Send(new CreateGovernorateCommand(request.Name), ct);
            return result.ToActionResult(id =>
                StatusCode(201, ApiResponse<object>.SuccessResponse(
                    new { id }, "Governorate created successfully.")));
        }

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


        [HttpPatch("routes/{id:guid}/fare")]
        public async Task<IActionResult> UpdateFare(
            Guid id, [FromBody] UpdateFareRequest request, CancellationToken ct)
        {
            var result = await sender.Send(new UpdateRouteFareCommand(id, request.NewFareEgp), ct);
            return result.ToActionResult(_ => NoContent());
        }
    }
}
