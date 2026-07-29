using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Complaints.Commands.DeleteComplaint;

public sealed record DeleteComplaintCommand(Guid Id) : IRequest<Result<Deleted>>;
