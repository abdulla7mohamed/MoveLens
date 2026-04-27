using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Complaints;
using MoveLens.Application.Features.Complaints.Commands.Submit;
using MoveLens.Application.Features.Complaints.Commands.UpdateStatus;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Application.Features.Complaints.Queries.GetAllComplaints;
using MoveLens.Application.Features.Complaints.Queries.GetUserComplaints;
using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.API.Controllers.Public;



[Authorize]
[ApiController]
[Route("api/complaints")]
[Produces("application/json")]
public sealed class ComplaintsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Submit(
        [FromBody] SubmitComplaintRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new SubmitComplaintCommand(
                request.RouteId,
                request.Type,
                request.Description), ct);

        return result.ToActionResult(id =>
            StatusCode(201, ApiResponse<object>.SuccessResponse(
                new { id }, "Complaint submitted successfully.")));
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyComplaints(CancellationToken ct)
    {
        var result = await sender.Send(new GetUserComplaintsQuery(), ct);
        return result.ToActionResult(list =>
            Ok(ApiResponse<List<ComplaintDto>>.SuccessResponse(list)));
    }

  
}


