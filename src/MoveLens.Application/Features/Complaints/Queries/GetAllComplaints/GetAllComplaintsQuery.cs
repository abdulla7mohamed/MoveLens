using MediatR;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Enums;


namespace MoveLens.Application.Features.Complaints.Queries.GetAllComplaints;

public sealed record GetAllComplaintsQuery(ComplaintStatus? Status)
    : IRequest<Result<List<ComplaintDto>>>;
