using MediatR;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Application.Features.Ai.Dtos;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.AI.Queries.GetAiTripPlan;

public sealed class GetAiTripPlanQueryHandler(IAiService aiService)
    : IRequestHandler<GetAiTripPlanQuery, Result<AiTripPlanResponse>>
{
    public async Task<Result<AiTripPlanResponse>> Handle(GetAiTripPlanQuery query, CancellationToken ct)
    {
        var request = new AiTripPlanRequest(query.City, query.Budget, query.Mood);
        return await aiService.GetTripPlanAsync(request, ct);
    }
}