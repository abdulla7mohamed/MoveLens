using global::MoveLens.Application.Common.Interfaces.Services;
using global::MoveLens.Application.Features.Ai.Dtos;
using global::MoveLens.Domain.Common.Results;
using MediatR;

namespace MoveLens.Application.Features.AI.Queries.GetAiRoute;

public sealed class GetAiRouteQueryHandler(IAiService aiService)
    : IRequestHandler<GetAiRouteQuery, Result<AiRouteResponse>>
{
    public async Task<Result<AiRouteResponse>> Handle(GetAiRouteQuery query, CancellationToken ct)
    {
        var request = new AiRouteRequest(query.From, query.To);
        return await aiService.GetRouteAsync(request, ct);
    }
}
