using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.Application.Features.Complaints.Dtos;

public sealed record ComplaintDto(
    Guid Id,
    Guid UserId,
    Guid? RouteId,
    ComplaintType Type,
    string TypeName,
    ComplaintStatus Status,
    string StatusName,
    string Description,
    string? AdminNote,
    DateTimeOffset CreatedAtUtc);