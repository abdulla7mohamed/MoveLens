namespace MoveLens.Application.Features.Transport.Dtos;

public sealed record StationDto(
    Guid Id,
    Guid GovernorateId,
    string GovernorateName,
    string Name,
    double Latitude,
    double Longitude);
