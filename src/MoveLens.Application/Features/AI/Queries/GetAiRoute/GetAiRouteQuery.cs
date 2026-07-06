using global::MoveLens.Application.Features.Ai.Dtos;
using global::MoveLens.Domain.Common.Results;
using MediatR;

namespace MoveLens.Application.Features.AI.Queries.GetAiRoute;


public sealed record GetAiRouteQuery(string From, string To)
    : IRequest<Result<AiRouteResponse>>;
