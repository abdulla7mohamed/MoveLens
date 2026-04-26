using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Entities;

namespace MoveLens.Infrastructure.Caching;


public sealed class TransportCacheService(
    IStationRepository stationRepository,
    ITransportRouteRepository routeRepository,
    IMemoryCache cache,
    ILogger<TransportCacheService> logger)
    : ITransportCacheService
{
    private const string StationsCacheKey = "transport:stations:v1";
    private const string RoutesCacheKey = "transport:routes:v1";

    private static readonly MemoryCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
        SlidingExpiration = TimeSpan.FromMinutes(10),
        Priority = CacheItemPriority.High,
    };

    public async Task<Dictionary<Guid, Station>> GetStationsAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue(StationsCacheKey, out Dictionary<Guid, Station>? cached)
            && cached is not null)
        {
            logger.LogDebug("Stations loaded from cache.");
            return cached;
        }

        logger.LogInformation("Stations cache miss — loading from DB.");
        var stations = (await stationRepository.GetAllActiveAsync(ct))
            .ToDictionary(s => s.Id);

        cache.Set(StationsCacheKey, stations, CacheOptions);
        return stations;
    }

    public async Task<IReadOnlyList<TransportRoute>> GetRoutesAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue(RoutesCacheKey, out IReadOnlyList<TransportRoute>? cached)
            && cached is not null)
        {
            logger.LogDebug("Routes loaded from cache.");
            return cached;
        }

        logger.LogInformation("Routes cache miss — loading from DB.");
        var routes = await routeRepository.GetAllActiveAsync(ct);
        cache.Set(RoutesCacheKey, routes, CacheOptions);
        return routes;
    }

    public void InvalidateAll()
    {
        cache.Remove(StationsCacheKey);
        cache.Remove(RoutesCacheKey);
        logger.LogInformation("Transport cache invalidated.");
    }
}