using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Transport;
using MoveLens.Application.Features.Transport.Commands.Governorate;
using MoveLens.Application.Features.Transport.Commands.Route.CreateTransportRoute;
using MoveLens.Application.Features.Transport.Commands.Route.DeleteTransportRoute;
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

        [HttpGet("governorates/{id:guid}/edit")]
        public async Task<IActionResult> GetGovernorateForEdit(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new MoveLens.Application.Features.Transport.Queries.GetGovernorateForEdit.GetGovernorateForEditQuery(id), ct);
            return result.ToActionResult(dto =>
                Ok(ApiResponse<MoveLens.Application.Features.Transport.Dtos.UpdateGovernorateDto>.SuccessResponse(dto)));
        }

        [HttpPut("governorates/{id:guid}")]
        public async Task<IActionResult> UpdateGovernorate(
            Guid id, [FromBody] UpdateGovernorateRequest request, CancellationToken ct)
        {
            var result = await sender.Send(new UpdateGovernorateCommand(id, request.Name), ct);
            return result.ToActionResult(_ => NoContent());
        }

        [HttpPost("stations")]
        public async Task<IActionResult> CreateStation(
            [FromBody] CreateStationRequest request, CancellationToken ct)
        {
            var result = await sender.Send(
                new CreateStationCommand(
                    request.GovernorateId,
                    request.Name), ct);

            return result.ToActionResult(id =>
                StatusCode(201, ApiResponse<object>.SuccessResponse(
                    new { id }, "Station created successfully.")));
        }

        [HttpGet("stations/{id:guid}/edit")]
        public async Task<IActionResult> GetStationForEdit(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new MoveLens.Application.Features.Transport.Queries.GetStationForEdit.GetStationForEditQuery(id), ct);
            return result.ToActionResult(dto =>
                Ok(ApiResponse<MoveLens.Application.Features.Transport.Dtos.UpdateStationDto>.SuccessResponse(dto)));
        }

        [HttpPut("stations/{id:guid}")]
        public async Task<IActionResult> UpdateStation(
            Guid id, [FromBody] UpdateStationRequest request, CancellationToken ct)
        {
            var result = await sender.Send(new UpdateStationCommand(id, request.Name), ct);
            return result.ToActionResult(_ => NoContent());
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

        [HttpGet("routes/{id:guid}/edit")]
        public async Task<IActionResult> GetRouteForEdit(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new MoveLens.Application.Features.Transport.Queries.GetRouteForEdit.GetRouteForEditQuery(id), ct);
            return result.ToActionResult(dto =>
                Ok(ApiResponse<MoveLens.Application.Features.Transport.Dtos.UpdateRouteDto>.SuccessResponse(dto)));
        }

        [HttpPut("routes/{id:guid}")]
        public async Task<IActionResult> UpdateRoute(
            Guid id, [FromBody] UpdateRouteRequest request, CancellationToken ct)
        {
            var result = await sender.Send(new MoveLens.Application.Features.Transport.Commands.Route.UpdateRouteCommand(
                id, request.TransportType, request.Name, request.DurationMinutes, request.OfficialFareEgp, request.WaitingTimeMinutes), ct);
            return result.ToActionResult(_ => NoContent());
        }

        [HttpPatch("routes/{id:guid}/fare")]
        public async Task<IActionResult> UpdateFare(
            Guid id, [FromBody] UpdateFareRequest request, CancellationToken ct)
        {
            var result = await sender.Send(new UpdateRouteFareCommand(id, request.NewFareEgp), ct);
            return result.ToActionResult(_ => NoContent());
        }

        [HttpDelete("governorates/{id:guid}")]
        public async Task<IActionResult> DeleteGovernorate(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new DeleteGovernorateCommand(id), ct);
            return result.ToActionResult(_ => NoContent());
        }

        [HttpDelete("stations/{id:guid}")]
        public async Task<IActionResult> DeleteStation(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new DeleteStationCommand(id), ct);
            return result.ToActionResult(_ => NoContent());
        }

        [HttpDelete("routes/{id:guid}")]
        public async Task<IActionResult> DeleteRoute(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new DeleteTransportRouteCommand(id), ct);
            return result.ToActionResult(_ => NoContent());
        }
    }
}
