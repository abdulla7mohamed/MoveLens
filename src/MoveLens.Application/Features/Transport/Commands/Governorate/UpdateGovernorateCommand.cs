using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Transport.Commands.Governorate;

public sealed record UpdateGovernorateCommand(Guid Id, string Name) : IRequest<Result<Updated>>;
