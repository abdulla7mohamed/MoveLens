using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.Application.Features.Complaints.Commands.UpdateStatus;


public sealed record UpdateComplaintStatusCommand(
    Guid ComplaintId,
    ComplaintStatus NewStatus,
    string? AdminNote
) : IRequest<Result<Updated>>;
