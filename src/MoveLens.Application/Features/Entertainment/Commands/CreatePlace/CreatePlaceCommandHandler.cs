using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Entities;

namespace MoveLens.Application.Features.Entertainment.Commands.CreatePlace;

public sealed class CreatePlaceCommandHandler(
    IPlaceRepository repo,
    ILogger<CreatePlaceCommandHandler> logger)
    : IRequestHandler<CreatePlaceCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreatePlaceCommand command, CancellationToken ct)
    {
        var result = Place.Create(
            command.GovernorateId,
            command.Name,
            command.Description,
            command.Category,
            command.Address,

            command.Moods,
            command.PhotoUrls,

            command.EntryFeeEgp,
            command.DiscountPercent,

            0,

            command.AvailableDays,

            command.Tags,
            command.Facilities,

            command.OpeningHours,
            command.PhoneNumber);

        if (result.IsError)
            return result.Errors;

        await repo.AddAsync(result.Value, ct);

        logger.LogInformation(
            "Place created: {Name} | Category: {Category}",
            command.Name, command.Category);

        return result.Value.Id;
    }
}
