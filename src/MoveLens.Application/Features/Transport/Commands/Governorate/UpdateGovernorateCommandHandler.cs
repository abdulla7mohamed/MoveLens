using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
using Microsoft.Extensions.Logging;

namespace MoveLens.Application.Features.Transport.Commands.Governorate;

public sealed class UpdateGovernorateCommandHandler(
    IGovernorateRepository governorateRepository,
    ILogger<UpdateGovernorateCommandHandler> logger)
    : IRequestHandler<UpdateGovernorateCommand, Result<Updated>>
{
    public async Task<Result<Updated>> Handle(UpdateGovernorateCommand request, CancellationToken cancellationToken)
    {
        var governorate = await governorateRepository.GetByIdAsync(request.Id, cancellationToken);
        if (governorate is null)
            return TransportErrors.Governorate.NotFound(request.Id);

        var updateResult = governorate.Update(request.Name);
        if (!updateResult.IsSuccess)
            return updateResult;

        await governorateRepository.UpdateAsync(governorate, cancellationToken);
        logger.LogInformation("Governorate {Id} updated successfully", governorate.Id);

        return Result.Updated;
    }
}
