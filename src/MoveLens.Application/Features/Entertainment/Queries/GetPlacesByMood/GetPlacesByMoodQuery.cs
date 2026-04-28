using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Users.Enums;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlacesByMood
{
    public sealed record GetPlacesByMoodQuery(
        Guid GovernorateId,
        OutingMood Mood
    ) : IRequest<Result<List<PlaceSummaryDto>>>;
}
