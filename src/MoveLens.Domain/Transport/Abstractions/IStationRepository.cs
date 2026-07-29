using MoveLens.Domain.Transport.Entities;

namespace MoveLens.Domain.Transport.Abstractions;

public interface IStationRepository
{
    Task<Station?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Station>> GetAllActiveAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Station>> GetByGovernorateAsync(Guid governorateId, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(Guid governorateId, string name, CancellationToken ct = default);
    Task AddAsync(Station station, CancellationToken ct = default);
    Task UpdateAsync(Station station, CancellationToken ct = default);
}