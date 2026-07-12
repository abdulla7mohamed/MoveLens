    using MediatR;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using MoveLens.Api.Extensions;
    using MoveLens.Api.Models;
    using MoveLens.API.Requests.Entertainment;
    using MoveLens.Application.Features.Entertainment.Commands.CreatePlace;
using MoveLens.Application.Features.Entertainment.Commands.DeletePlace;
using MoveLens.Application.Features.Entertainment.Commands.UpdatePlace;

namespace MoveLens.API.Controllers.Admin
    {
        [Authorize(Roles = "Admin")]
        [ApiController]
        [Route("api/admin/entertainment")]
        [Produces("application/json")]
        public sealed class EntertainmentAdminController(ISender sender) : ControllerBase
        {
            [HttpPost("places")]
            public async Task<IActionResult> CreatePlace(
                [FromBody] CreatePlaceRequest request, CancellationToken ct)
            {
            var result = await sender.Send(
              new CreatePlaceCommand(
                    request.GovernorateId,
                    request.Name,
                    request.Description,
                    request.Category,
                    request.Address,

                    request.EntryFeeEgp,
                    request.DiscountPercent,

                    request.OpeningHours,
                    request.PhoneNumber,

                    request.AvailableDays,

                    request.Tags,
                    request.Facilities,

                    request.Moods,
                    request.PhotoUrls), ct);

            return result.ToActionResult(id =>
                    StatusCode(201, ApiResponse<object>.SuccessResponse(
                        new { id }, "Place created successfully.")));
            }

            [HttpDelete("places/{id:guid}")]
            public async Task<IActionResult> DeletePlace(Guid id, CancellationToken ct)
            {
                var result = await sender.Send(new DeletePlaceCommand(id), ct);
                return result.ToActionResult(_ => NoContent());
            }

            [HttpGet("places/{id:guid}/edit")]
            public async Task<IActionResult> GetPlaceForEdit(Guid id, CancellationToken ct)
            {
                var result = await sender.Send(new MoveLens.Application.Features.Entertainment.Queries.GetPlaceForEdit.GetPlaceForEditQuery(id), ct);
                return result.ToActionResult(dto =>
                    Ok(ApiResponse<MoveLens.Application.Features.Entertainment.Dtos.UpdatePlaceDto>.SuccessResponse(dto)));
            }

            [HttpPut("places/{id:guid}")]
            public async Task<IActionResult> UpdatePlace(
                Guid id, [FromBody] UpdatePlaceRequest request, CancellationToken ct)
            {
                var result = await sender.Send(
                        new UpdatePlaceCommand(
                            id,
                        request.Name,
                        request.Description,
                        request.Category,
                        request.Address,
                        request.EntryFeeEgp,
                        request.DiscountPercent,
                        request.OpeningHours,
                        request.PhoneNumber,
                        request.AvailableDays,
                        request.Tags,
                        request.Facilities,
                        request.Moods,
                        request.PhotoUrls), ct);

                return result.ToActionResult(_ => NoContent());
            }
        }
    }