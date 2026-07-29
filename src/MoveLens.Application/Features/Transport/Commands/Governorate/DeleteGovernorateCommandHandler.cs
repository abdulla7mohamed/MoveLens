using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
using GovernorateDomain = MoveLens.Domain.Transport.Entities.Governorate;

namespace MoveLens.Application.Features.Transport.Commands.Governorate;

public sealed class DeleteGovernorateCommandHandler(
    IGovernorateRepository repo,
    ILogger<DeleteGovernorateCommandHandler> logger)
    : IRequestHandler<DeleteGovernorateCommand, Result<Deleted>>
{
    public async Task<Result<Deleted>> Handle(
        DeleteGovernorateCommand command, CancellationToken ct)
    {
        var governorate = await repo.GetByIdAsync(command.Id, ct);
        if (governorate is null)
            return TransportErrors.Governorate.NotFound(command.Id);

        governorate.Deactivate();
        await repo.UpdateAsync(governorate, ct);

        logger.LogInformation("Governorate {Id} deactivated (soft-deleted)", command.Id);
        return Result.Deleted;
    }
}
