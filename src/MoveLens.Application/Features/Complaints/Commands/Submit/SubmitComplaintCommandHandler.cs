using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Abstractions;
using MoveLens.Domain.Complaints.Entities;

namespace MoveLens.Application.Features.Complaints.Commands.Submit;


public sealed class SubmitComplaintCommandHandler(
    IComplaintRepository repo,
    IUser currentUser,
    ILogger<SubmitComplaintCommandHandler> logger)
    : IRequestHandler<SubmitComplaintCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        SubmitComplaintCommand command, CancellationToken ct)
    {
        if (!Guid.TryParse(currentUser.Id, out var userId))
            return Error.Unauthorized("Auth.Unauthorized", "User is not authenticated.");

        var result = Complaint.Create(
            userId,
            command.RouteId == Guid.Empty ? null : command.RouteId,
            command.Type,
            command.Description);

        if (result.IsError)
            return result.Errors;

        await repo.AddAsync(result.Value, ct);

        logger.LogInformation(
            "Complaint submitted by {UserId} | Type: {Type}",
            userId, command.Type);

        return result.Value.Id;
    }
}