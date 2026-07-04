using MoveLens.Domain.Complaints.Entities;
using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.Domain.Complaints.Abstractions;

public interface IComplaintRepository
{
    Task<Complaint?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Complaint>> GetByUserAsync(Guid userId, CancellationToken ct = default);

    Task<IReadOnlyList<Complaint>> GetAllAsync(
        ComplaintStatus? status = null,
        CancellationToken ct = default);

    Task AddAsync(Complaint complaint, CancellationToken ct = default);

    Task UpdateAsync(Complaint complaint, CancellationToken ct = default);

    Task DeleteAsync(Complaint complaint, CancellationToken ct = default);
}