using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.Application.Features.Notifications.Commands.DeleteNotification;
using MoveLens.Application.Features.Notifications.Commands.MarkAsRead;
using MoveLens.Application.Features.Notifications.Commands.ReadAll;
using MoveLens.Application.Features.Notifications.Dtos;
using MoveLens.Application.Features.Notifications.Queries.GetMyNotifications;

namespace MoveLens.Api.Controllers;


[Authorize]
[ApiController]
[Route("api/notifications")]
[Produces("application/json")]
public sealed class NotificationsController(ISender sender) : ControllerBase
{
    
    [HttpGet]
    public async Task<IActionResult> GetMyNotifications(
        [FromQuery] bool unreadOnly = false,
        CancellationToken ct = default)
    {
        var result = await sender.Send(
            new GetMyNotificationsQuery(unreadOnly), ct);

        return result.ToActionResult(summary =>
            Ok(ApiResponse<NotificationSummaryDto>.SuccessResponse(summary)));
    }

   
    [HttpPatch("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new MarkAsReadCommand(id), ct);
        return result.ToActionResult(_ => NoContent());
    }

 
    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
    {
        var result = await sender.Send(new MarkAllAsReadCommand(), ct);
        return result.ToActionResult(_ => NoContent());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteNotification(Guid id, CancellationToken ct)
    {
        var result = await sender.Send( new DeleteNotificationCommand(id), ct);
        return result.ToActionResult(_ => NoContent());
    }
}
