using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Complaints.Commands.Submit;


public sealed record SubmitReportCommand(
    string ViolationKey,     
    Guid? FromStationId,
    Guid? ToStationId,
    string Description,
    string? VehicleInfo,       
    List<string> AttachmentUrls   
) : IRequest<Result<ReportSubmittedDto>>;
