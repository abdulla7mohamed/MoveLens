using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.Application.Features.Notifications.Commands.SendNotification;
using MoveLens.Domain.Notifications.Enums;

namespace MoveLens.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/notifications")]
    [Produces("application/json")]
    public sealed class NotificationsAdminController(ISender sender) : ControllerBase
    {

        [HttpPost("send")]
        public async Task<IActionResult> Send(
            [FromBody] SendNotificationRequest request, CancellationToken ct)
        {
            var result = await sender.Send(
                new SendNotificationCommand(
                    request.UserId,
                    request.Type,
                    request.Title,
                    request.Body,
                    request.ReferenceId), ct);

            return result.ToActionResult(id =>
                StatusCode(201, ApiResponse<object>.SuccessResponse(
                    new { id }, "Notification sent successfully.")));
        }
    }
}
public sealed record SendNotificationRequest(
    Guid UserId,
    NotificationType Type,
    string Title,
    string Body,
    Guid? ReferenceId = null);