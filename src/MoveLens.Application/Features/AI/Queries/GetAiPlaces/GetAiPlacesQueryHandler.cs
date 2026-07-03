using MediatR;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Application.Features.Ai.Dtos;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.AI.Queries.GetAiPlaces;

public sealed class GetAiPlacesQueryHandler(IAiService aiService)
    : IRequestHandler<GetAiPlacesQuery, Result<List<AiPlaceDto>>>
{
    public async Task<Result<List<AiPlaceDto>>> Handle(GetAiPlacesQuery query, CancellationToken ct)
    {
        return await aiService.GetPlacesAsync(query.City, query.PlaceType, ct);
    }
}
