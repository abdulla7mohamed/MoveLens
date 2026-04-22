using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
using GovernorateDomain = MoveLens.Domain.Transport.Entities.Governorate;

namespace MoveLens.Application.Features.Transport.Commands.Governorate;

public sealed class CreateGovernorateCommandHandler(
    IGovernorateRepository repo,
    ILogger<CreateGovernorateCommandHandler> logger)
    : IRequestHandler<CreateGovernorateCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateGovernorateCommand command, CancellationToken ct)
    {
        if (await repo.ExistsByNameAsync(command.Name, ct))
            return TransportErrors.Governorate.AlreadyExists;

        var result = GovernorateDomain.Create(command.Name);
        if (result.IsError) return result.Errors;

        await repo.AddAsync(result.Value, ct);
        logger.LogInformation("Governorate created: {Name}", command.Name);
        return result.Value.Id;
    }
}
