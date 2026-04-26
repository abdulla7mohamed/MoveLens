using MoveLens.Domain.Transport.Entities;

namespace MoveLens.Application.Common.Interfaces.Services;

public interface ITransportCacheService
{
    Task<Dictionary<Guid, Station>> GetStationsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TransportRoute>> GetRoutesAsync(CancellationToken ct = default);
    void InvalidateAll();
}