using MediatR;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Abstractions;
using MoveLens.Domain.Complaints.Entities;


namespace MoveLens.Application.Features.Complaints.Queries.GetUserComplaints;

public sealed class GetUserComplaintsQueryHandler(
    IComplaintRepository repo,
    IUser currentUser)
    : IRequestHandler<GetUserComplaintsQuery, Result<List<ComplaintDto>>>
{
    public async Task<Result<List<ComplaintDto>>> Handle(
        GetUserComplaintsQuery query, CancellationToken ct)
    {
        if (!Guid.TryParse(currentUser.Id, out var userId))
            return Error.Unauthorized("Auth.Unauthorized", "User is not authenticated.");

        var complaints = await repo.GetByUserAsync(userId, ct);
        return complaints.Select(ToDto).ToList();
    }

    private static ComplaintDto ToDto(Complaint c) =>
        new(c.Id, c.UserId, c.RouteId,
            c.Type, c.Type.ToString(),
            c.Status, c.Status.ToString(),
            c.Description, c.AdminNote,
            c.CreatedAtUtc);
}
