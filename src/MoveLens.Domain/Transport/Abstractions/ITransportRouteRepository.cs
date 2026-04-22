using MoveLens.Domain.Transport.Entities;

namespace MoveLens.Domain.Transport.Abstractions;

public interface ITransportRouteRepository
{
    Task<TransportRoute?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TransportRoute>> GetAllActiveAsync(CancellationToken ct = default);
    Task AddAsync(TransportRoute route, CancellationToken ct = default);
    Task UpdateAsync(TransportRoute route, CancellationToken ct = default);
}