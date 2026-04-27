using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Controllers.Public;
using MoveLens.API.Requests.Entertainment;
using MoveLens.Application.Features.Entertainment.Commands.CreatePlace;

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
                    request.Latitude,
                    request.Longitude,
                    request.Address,
                    request.Moods,
                    request.PhotoUrls), ct);

            return result.ToActionResult(id =>
                StatusCode(201, ApiResponse<object>.SuccessResponse(
                    new { id }, "Place created successfully.")));
        }
    }
}