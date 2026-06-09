using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Enums;

namespace MoveLens.Application.Features.Entertainment.Commands.CreatePlace;

public sealed record CreatePlaceCommand(
    Guid GovernorateId,
    string Name,
    string Description,
    PlaceCategory Category,
    string? Address,

    decimal EntryFeeEgp,
    int? DiscountPercent,

    string? OpeningHours,
    string? PhoneNumber,

    string? AvailableDays,

    List<string> Tags,
    List<string> Facilities,

    List<OutingMood> Moods,
    List<string> PhotoUrls
) : IRequest<Result<Guid>>;
