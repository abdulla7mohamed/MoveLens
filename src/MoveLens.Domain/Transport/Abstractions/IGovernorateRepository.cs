using MoveLens.Domain.Transport.Entities;

namespace MoveLens.Domain.Transport.Abstractions;

public interface IGovernorateRepository
{
    Task<Governorate?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Governorate>> GetAllActiveAsync(CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
    Task AddAsync(Governorate governorate, CancellationToken ct = default);
    Task UpdateAsync(Governorate governorate, CancellationToken ct = default);
}
