using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Users.Enums;

namespace MoveLens.Application.Features.Entertainment.Commands.CreatePlace;

public sealed record CreatePlaceCommand(
    Guid GovernorateId,
    string Name,
    string Description,
    PlaceCategory Category,
    double Latitude,
    double Longitude,
    string? Address,
    List<OutingMood> Moods,
    List<string> PhotoUrls
) : IRequest<Result<Guid>>;



