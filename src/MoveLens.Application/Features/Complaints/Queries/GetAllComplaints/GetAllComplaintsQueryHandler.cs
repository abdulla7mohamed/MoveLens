using MediatR;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Application.Features.Complaints.Queries.GetUserComplaints;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Abstractions;


namespace MoveLens.Application.Features.Complaints.Queries.GetAllComplaints;

public sealed class GetAllComplaintsQueryHandler(IComplaintRepository repo)
    : IRequestHandler<GetAllComplaintsQuery, Result<List<ComplaintDto>>>
{
    public async Task<Result<List<ComplaintDto>>> Handle(
        GetAllComplaintsQuery query, CancellationToken ct)
    {
        var complaints = await repo.GetAllAsync(query.Status, ct);

        return complaints.Select(c =>
            new ComplaintDto(
                c.Id, c.UserId, c.RouteId,
                c.Type, c.Type.ToString(),
                c.Status, c.Status.ToString(),
                c.Description, c.AdminNote,
                c.CreatedAtUtc))
            .ToList();
    }
}