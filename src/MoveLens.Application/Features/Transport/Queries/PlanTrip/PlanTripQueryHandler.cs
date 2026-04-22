using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Entities;
using MoveLens.Domain.Transport.Enums;
using MoveLens.Domain.Transport.Errors;

namespace MoveLens.Application.Features.Transport.Queries.PlanTrip;

public sealed class PlanTripQueryHandler(
    IStationRepository stationRepository,
    ITransportRouteRepository routeRepository,
    IMapService mapService,
    IMemoryCache cache)
    : IRequestHandler<PlanTripQuery, Result<TripPlanDto>>
{

    private const int TransferPenalty = 5;   
    private const string StationsCacheKey = "transport:stations";
    private const string RoutesCacheKey = "transport:routes";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

 

    public async Task<Result<TripPlanDto>> Handle(
        PlanTripQuery query, CancellationToken ct)
    {
       
        var stations = await LoadStationsAsync(ct);
        var routes = await LoadRoutesAsync(ct);

       
        if (!stations.TryGetValue(query.FromStationId, out var fromStation))
            return TransportErrors.Station.NotFound(query.FromStationId);

        if (!stations.TryGetValue(query.ToStationId, out var toStation))
            return TransportErrors.Station.NotFound(query.ToStationId);

      
        var graph = BuildGraph(routes, query.Preference);

        // 4️⃣ Run Dijkstra
        var (prev, prevEdge) = RunDijkstra(graph, query.FromStationId);

     
        if (!prev.ContainsKey(query.ToStationId))
            return TransportErrors.Route.NoRoutesFound;

       
        var path = ReconstructPath(query.ToStationId, prev, prevEdge);

    
        var (steps, totalFare, staticDuration) = BuildSteps(path, stations);

       
        var mapInfo = await TryGetMapInfoAsync(fromStation, toStation, ct);
        int totalMinutes = mapInfo?.DurationSeconds / 60 ?? staticDuration;
        string polyline = mapInfo?.Polyline ?? string.Empty;

        return new TripPlanDto(
            FromStationId: fromStation.Id,
            FromStationName: fromStation.Name,
            ToStationId: toStation.Id,
            ToStationName: toStation.Name,
            Preference: query.Preference,
            Steps: steps,
            TotalDurationMinutes: totalMinutes,
            TotalFareEgp: totalFare,
            TotalTransfers: steps.Count - 1,
            Polyline: polyline);
    }


    private async Task<Dictionary<Guid, Station>> LoadStationsAsync(CancellationToken ct)
    {
        if (cache.TryGetValue(StationsCacheKey, out Dictionary<Guid, Station>? cached) && cached is not null)
            return cached;

        var stations = (await stationRepository.GetAllActiveAsync(ct))
            .ToDictionary(s => s.Id);

        cache.Set(StationsCacheKey, stations, CacheDuration);
        return stations;
    }

    private async Task<IReadOnlyList<TransportRoute>> LoadRoutesAsync(CancellationToken ct)
    {
        if (cache.TryGetValue(RoutesCacheKey, out IReadOnlyList<TransportRoute>? cached) && cached is not null)
            return cached;

        var routes = await routeRepository.GetAllActiveAsync(ct);
        cache.Set(RoutesCacheKey, routes, CacheDuration);
        return routes;
    }

    // ── Graph Builder ─────────────────────────────────────────────────────────


    private static Dictionary<Guid, List<Edge>> BuildGraph(
        IReadOnlyList<TransportRoute> routes,
        RoutePreference preference)
    {
        var graph = new Dictionary<Guid, List<Edge>>(routes.Count * 2);

        foreach (var route in routes)
        {
           
            if (!graph.ContainsKey(route.FromStationId))
                graph[route.FromStationId] = [];
            if (!graph.ContainsKey(route.ToStationId))
                graph[route.ToStationId] = [];

            // ── Weight Strategy ───────────────────────────────────────────────
            double weight = preference switch
            {
                
                RoutePreference.Fastest =>
                    route.DurationMinutes + route.WaitingTimeMinutes,

                
                RoutePreference.Cheapest =>
                    (double)route.OfficialFareEgp,

              
                RoutePreference.FewestTransfers => 1,

                
                RoutePreference.Balanced =>
                    route.DurationMinutes + route.WaitingTimeMinutes + TransferPenalty,

                _ => route.DurationMinutes
            };

            graph[route.FromStationId].Add(new Edge(route.ToStationId, weight, route));
        }

        return graph;
    }

    // ── Dijkstra Algorithm ────────────────────────────────────────────────────

    private static (Dictionary<Guid, Guid> Prev, Dictionary<Guid, TransportRoute> PrevEdge)
        RunDijkstra(Dictionary<Guid, List<Edge>> graph, Guid startId)
    {
        var dist = new Dictionary<Guid, double>(graph.Count);
        var prev = new Dictionary<Guid, Guid>(graph.Count);
        var prevEdge = new Dictionary<Guid, TransportRoute>(graph.Count);

        var pq = new PriorityQueue<Guid, double>();

        
        foreach (var node in graph.Keys)
            dist[node] = double.MaxValue;

       
        dist[startId] = 0;
        pq.Enqueue(startId, 0);

        while (pq.Count > 0)
        {
            
            var current = pq.Dequeue();
            var currentCost = dist.GetValueOrDefault(current, double.MaxValue);

           
            if (!graph.TryGetValue(current, out var neighbors))
                continue;

            foreach (var edge in neighbors)
            {
             
                var neighborDist = dist.GetValueOrDefault(edge.To, double.MaxValue);
                var newCost = currentCost + edge.Weight;

                if (newCost < neighborDist)
                {
                    dist[edge.To] = newCost;
                    prev[edge.To] = current;
                    prevEdge[edge.To] = edge.Route;

                    pq.Enqueue(edge.To, newCost);
                }
            }
        }

        return (prev, prevEdge);
    }

    // ── Path Reconstruction ───────────────────────────────────────────────────

    private static List<TransportRoute> ReconstructPath(
        Guid destination,
        Dictionary<Guid, Guid> prev,
        Dictionary<Guid, TransportRoute> prevEdge)
    {
        var path = new List<TransportRoute>();
        var current = destination;

        while (prev.TryGetValue(current, out var parent))
        {
            path.Add(prevEdge[current]);
            current = parent;
        }

        path.Reverse();
        return path;
    }

    // ── Build Steps ───────────────────────────────────────────────────────────

    private static (List<TripStepDto> Steps, decimal TotalFare, int StaticDuration)
        BuildSteps(List<TransportRoute> path, Dictionary<Guid, Station> stations)
    {
        var steps = new List<TripStepDto>(path.Count);
        decimal totalFare = 0;
        int staticDuration = 0;

        for (int i = 0; i < path.Count; i++)
        {
            var route = path[i];
            totalFare += route.OfficialFareEgp;
            staticDuration += route.DurationMinutes + route.WaitingTimeMinutes;

            stations.TryGetValue(route.FromStationId, out var boarding);
            stations.TryGetValue(route.ToStationId, out var dropOff);

            steps.Add(new TripStepDto(
                StepNumber: i + 1,
                TransportType: route.TransportType,
                TransportTypeName: route.TransportType.ToString(),
                RouteName: route.Name,
                BoardingPoint: boarding?.Name ?? "Unknown",
                DropOffPoint: dropOff?.Name ?? "Unknown",
                DurationMinutes: route.DurationMinutes,
                WaitingTimeMinutes: route.WaitingTimeMinutes,
                FareEgp: route.OfficialFareEgp));
        }

        return (steps, totalFare, staticDuration);
    }

    // ── Google Maps Fallback ──────────────────────────────────────────────────

    private async Task<MapRouteInfo?> TryGetMapInfoAsync(
        Station from, Station to, CancellationToken ct)
    {
        try
        {
            return await mapService.GetRouteInfoAsync(
                from.Latitude, from.Longitude,
                to.Latitude, to.Longitude,
                ct);
        }
        catch
        {
            return null;
        }
    }

    // ── Edge Record ───────────────────────────────────────────────────────────

    private sealed record Edge(Guid To, double Weight, TransportRoute Route);
}