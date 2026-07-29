using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Abstractions;
using MoveLens.Domain.Complaints.Errors;

namespace MoveLens.Application.Features.Complaints.Commands.DeleteComplaint;

public sealed class DeleteComplaintCommandHandler(
    IComplaintRepository repo,
    ILogger<DeleteComplaintCommandHandler> logger)
    : IRequestHandler<DeleteComplaintCommand, Result<Deleted>>
{
    public async Task<Result<Deleted>> Handle(
        DeleteComplaintCommand command, CancellationToken ct)
    {
        var complaint = await repo.GetByIdAsync(command.Id, ct);
        if (complaint is null)
            return ComplaintErrors.NotFound(command.Id);

        await repo.DeleteAsync(complaint, ct);

        logger.LogInformation("Complaint {Id} deleted", command.Id);
        return Result.Deleted;
    }
}
