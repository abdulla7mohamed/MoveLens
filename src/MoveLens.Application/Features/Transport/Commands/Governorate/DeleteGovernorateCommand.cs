using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Transport.Commands.Governorate;

public sealed record DeleteGovernorateCommand(Guid Id) : IRequest<Result<Deleted>>;
