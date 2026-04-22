namespace MoveLens.Application.Features.Transport.Dtos;

public sealed record GovernorateDto(
    Guid Id,
    string Name,
    bool IsActive);
