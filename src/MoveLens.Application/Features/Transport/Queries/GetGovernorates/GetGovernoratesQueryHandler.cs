using MediatR;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;

// ══════════════════════════════════════════════════════════════════════════════
// GET /api/transport/governorates
// ══════════════════════════════════════════════════════════════════════════════

namespace MoveLens.Application.Features.Transport.Queries.GetGovernorates;

public sealed class GetGovernoratesQueryHandler(IGovernorateRepository repo)
    : IRequestHandler<GetGovernoratesQuery, Result<List<GovernorateDto>>>
{
    public async Task<Result<List<GovernorateDto>>> Handle(
        GetGovernoratesQuery query, CancellationToken ct)
    {
        var list = await repo.GetAllActiveAsync(ct);
        return list
            .Select(g => new GovernorateDto(g.Id, g.Name, g.IsActive))
            .ToList();
    }
}
