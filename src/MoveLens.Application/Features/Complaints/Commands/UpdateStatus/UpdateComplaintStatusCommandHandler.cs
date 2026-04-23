using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Abstractions;
using MoveLens.Domain.Complaints.Errors;

namespace MoveLens.Application.Features.Complaints.Commands.UpdateStatus;

public sealed class UpdateComplaintStatusCommandHandler(
    IComplaintRepository repo,
    ILogger<UpdateComplaintStatusCommandHandler> logger)
    : IRequestHandler<UpdateComplaintStatusCommand, Result<Updated>>
{
    public async Task<Result<Updated>> Handle(
        UpdateComplaintStatusCommand command, CancellationToken ct)
    {
        var complaint = await repo.GetByIdAsync(command.ComplaintId, ct);
        if (complaint is null)
            return ComplaintErrors.NotFound(command.ComplaintId);

        var result = complaint.UpdateStatus(command.NewStatus, command.AdminNote);
        if (result.IsError)
            return result.Errors;

        await repo.UpdateAsync(complaint, ct);

        logger.LogInformation(
            "Complaint {Id} status updated to {Status}",
            command.ComplaintId, command.NewStatus);

        return Result.Updated;
    }
}