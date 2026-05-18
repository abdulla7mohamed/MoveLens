using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Controllers;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Complaints;
using MoveLens.Application.Features.Complaints.Commands.Submit;
using MoveLens.Application.Features.Complaints.Commands.UpdateStatus;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Application.Features.Complaints.Queries.GetAllComplaints;
using MoveLens.Application.Features.Complaints.Queries.GetUserComplaints;
using MoveLens.Application.Features.Complaints.Queries.GetViolationTypes;
using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.API.Controllers.Public;



[Authorize]
[ApiController]
[Route("api/complaints")]
[Produces("application/json")]
public sealed class ComplaintsController(ISender sender) : ControllerBase
{

    [HttpGet("violation-types")]
    public async Task<IActionResult> GetViolationTypes(CancellationToken ct)
    {
        var result = await sender.Send(new GetViolationTypesQuery(), ct);

        return result.ToActionResult(list =>
            Ok(ApiResponse<List<ViolationTypeDto>>.SuccessResponse(list)));
    }

    [HttpPost("report")]
    public async Task<IActionResult> SubmitReport(
        [FromBody] SubmitReportRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new SubmitReportCommand(
                request.ViolationKey,
                request.FromStationId,
                request.ToStationId,
                request.Description,
                request.VehicleInfo,
                request.AttachmentUrls), ct);

        return result.ToActionResult(data =>
            StatusCode(201, ApiResponse<ReportSubmittedDto>.SuccessResponse(
                data, data.ConfirmationTitle)));
    }


    [HttpGet("my")]
    public async Task<IActionResult> GetMyComplaints(CancellationToken ct)
    {
        var result = await sender.Send(
            new GetUserComplaintsQuery(), ct);

        return result.ToActionResult(list =>
            Ok(ApiResponse<List<ComplaintDto>>
                .SuccessResponse(list)));
    }
}


