using FluentValidation;
using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Enums;


namespace MoveLens.Application.Features.Complaints.Queries.GetUserComplaints;

public sealed record GetUserComplaintsQuery : IRequest<Result<List<ComplaintDto>>>;

