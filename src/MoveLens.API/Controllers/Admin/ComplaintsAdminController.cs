using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Complaints;
using MoveLens.Application.Features.Complaints.Commands.DeleteComplaint;
using MoveLens.Application.Features.Complaints.Commands.Submit;
using MoveLens.Application.Features.Complaints.Commands.UpdateStatus;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Application.Features.Complaints.Queries.GetAllComplaints;
using MoveLens.Application.Features.Complaints.Queries.GetUserComplaints;
using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.Api.Controllers.Admin;


[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/complaints")]
[Produces("application/json")]
public sealed class ComplaintsAdminController(ISender sender) : ControllerBase
{
    
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ComplaintStatus? status, CancellationToken ct)
    {
        var result = await sender.Send(new GetAllComplaintsQuery(status), ct);
        return result.ToActionResult(list =>
            Ok(ApiResponse<List<ComplaintDto>>.SuccessResponse(list)));
    }

   
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateStatusRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new UpdateComplaintStatusCommand(id, request.NewStatus, request.AdminNote), ct);

        return result.ToActionResult(_ => NoContent());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new DeleteComplaintCommand(id), ct);
        return result.ToActionResult(_ => NoContent());
    }
}
