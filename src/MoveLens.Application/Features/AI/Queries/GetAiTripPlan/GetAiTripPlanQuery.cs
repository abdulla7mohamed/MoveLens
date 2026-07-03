using MediatR;
using MoveLens.Application.Features.Ai.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Enums;

namespace MoveLens.Application.Features.AI.Queries.GetAiTripPlan;

public sealed record GetAiTripPlanQuery(
    string City,
    decimal Budget,
    OutingMood Mood) : IRequest<Result<AiTripPlanResponse>>;
