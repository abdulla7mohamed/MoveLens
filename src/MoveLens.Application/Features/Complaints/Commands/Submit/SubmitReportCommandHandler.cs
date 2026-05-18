using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Abstractions;
using MoveLens.Domain.Complaints.Entities;
using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.Application.Features.Complaints.Commands.Submit;

public sealed class SubmitReportCommandHandler(
    IComplaintRepository repo,
    IUser currentUser,
    ILogger<SubmitReportCommandHandler> logger)
    : IRequestHandler<SubmitReportCommand, Result<ReportSubmittedDto>>
{
    private static readonly Dictionary<string, ComplaintType> ViolationKeyMap = new()
    {
        ["overcharge"] = ComplaintType.Overcharging,
        ["no_meter"] = ComplaintType.VehicleCondition,
        ["rude"] = ComplaintType.Rudeness,
        ["deviation"] = ComplaintType.RouteDeviation,
        ["other"] = ComplaintType.Other,
    };

    public async Task<Result<ReportSubmittedDto>> Handle(
        SubmitReportCommand command, CancellationToken ct)
    {
        if (!Guid.TryParse(currentUser.Id, out var userId))
            return Error.Unauthorized("Auth.Unauthorized", "User is not authenticated.");

        if (!ViolationKeyMap.TryGetValue(command.ViolationKey, out var complaintType))
            return Error.Validation("Complaint.InvalidType", "Invalid violation type.");

        // Build description with optional vehicle info
        var fullDescription = string.IsNullOrWhiteSpace(command.VehicleInfo)
            ? command.Description
            : $"{command.Description}\n\nVehicle Info: {command.VehicleInfo}";

        var result = Complaint.Create(
            userId,
            routeId: command.FromStationId,   // reuse routeId for station reference
            type: complaintType,
            description: fullDescription);

        if (result.IsError) return result.Errors;

        await repo.AddAsync(result.Value, ct);

        logger.LogInformation(
            "Report submitted — Type: {Type} | User: {UserId}",
            complaintType, userId);

        return new ReportSubmittedDto(
            Success: true,
            ConfirmationTitle: "تم استلام البلاغ",
            ConfirmationBody: "سوف نقوم بمتابعة البلاغ وسوف نعلمك بنتيجة المراجعة",
            ViewCasesLabel: "عرض صفحه البلاغات والمخالفات",
            ComplaintId: result.Value.Id);
    }
}