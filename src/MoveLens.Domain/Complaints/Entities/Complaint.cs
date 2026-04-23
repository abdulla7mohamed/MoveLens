using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Enums;
using MoveLens.Domain.Complaints.Errors;

namespace MoveLens.Domain.Complaints.Entities;

public sealed class Complaint : AuditableEntity
{
    public Guid UserId { get; private set; }
    public Guid? RouteId { get; private set; }   // optional — مرتبط برحلة
    public ComplaintType Type { get; private set; }
    public ComplaintStatus Status { get; private set; }
    public string Description { get; private set; } = default!;
    public string? AdminNote { get; private set; }   // ملاحظة الأدمن عند المراجعة

    private Complaint() { }

    private Complaint(
        Guid id, Guid userId, Guid? routeId,
        ComplaintType type, string description,DateTime createdAtUtc)
        : base(id)
    {
        UserId = userId;
        RouteId = routeId;
        Type = type;
        Status = ComplaintStatus.Pending;
        Description = description;
        CreatedAtUtc = createdAtUtc;
    }

    public static Result<Complaint> Create(
        Guid userId, Guid? routeId,
        ComplaintType type, string? description)
    {
        if (userId == Guid.Empty)
            return ComplaintErrors.InvalidUser;

        if (string.IsNullOrWhiteSpace(description))
            return ComplaintErrors.DescriptionRequired;

        if (description.Trim().Length < 10)
            return ComplaintErrors.DescriptionTooShort;

        return new Complaint(Guid.NewGuid(), userId, routeId, type, description.Trim(), DateTime.UtcNow);
    }

    public Result<Updated> UpdateStatus(ComplaintStatus newStatus, string? adminNote)
    {
        if (Status == ComplaintStatus.Resolved || Status == ComplaintStatus.Rejected)
            return ComplaintErrors.AlreadyClosed;

        Status = newStatus;
        AdminNote = adminNote?.Trim();
        return Result.Updated;
    }
}