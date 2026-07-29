using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Entertainment.Commands.DeletePlace;

public sealed record DeletePlaceCommand(Guid Id) : IRequest<Result<Deleted>>;
