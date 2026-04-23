using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.Application.Features.Complaints.Commands.Submit;


public sealed record SubmitComplaintCommand(
    Guid RouteId,
    ComplaintType Type,
    string Description
) : IRequest<Result<Guid>>;
