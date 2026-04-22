namespace MoveLens.Application.Common.Interfaces.Services;

public interface IMapService
{
    Task<MapRouteInfo?> GetRouteInfoAsync(
        double originLat, double originLng,
        double destLat, double destLng,
        CancellationToken ct = default);
}

public sealed record MapRouteInfo(
    int DistanceMeters,
    int DurationSeconds,
    string Polyline);


