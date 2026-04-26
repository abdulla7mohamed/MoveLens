using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Application.Features.Transport.Services;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Entities;
using MoveLens.Domain.Transport.Enums;
using MoveLens.Domain.Transport.Errors;
using System.Diagnostics;

namespace MoveLens.Application.Features.Transport.Queries.PlanTrip;

public sealed class PlanTripQueryHandler(
    ITransportCacheService cacheService,
    IRouteWeightCalculator weightCalculator,
    IMapService mapService,
    ILogger<PlanTripQueryHandler> logger)
    : IRequestHandler<PlanTripQuery, Result<TripPlanDto>>
{
    public async Task<Result<TripPlanDto>> Handle(
        PlanTripQuery query, CancellationToken ct)
    {
        // 1️⃣ Load stations + routes (from cache)
        var stations = await cacheService.GetStationsAsync(ct);
        var routes = await cacheService.GetRoutesAsync(ct);

        // 2️⃣ Validate both stations exist
        if (!stations.TryGetValue(query.FromStationId, out var fromStation))
            return TransportErrors.Station.NotFound(query.FromStationId);

        if (!stations.TryGetValue(query.ToStationId, out var toStation))
            return TransportErrors.Station.NotFound(query.ToStationId);

        // 3️⃣ Build graph — timed for observability
        var sw = Stopwatch.StartNew();
        var graph = BuildGraph(routes, query.Preference);
        sw.Stop();
        logger.LogInformation(
            "Graph built — {Nodes} nodes | {Routes} routes | {Ms}ms",
            graph.Count, routes.Count, sw.ElapsedMilliseconds);

        // 4️⃣ Dijkstra — timed
        sw.Restart();
        var (prev, prevEdge) = RunDijkstra(
            graph, query.FromStationId, query.ToStationId);
        sw.Stop();
        logger.LogInformation(
            "Dijkstra done — Preference: {Pref} | {Ms}ms",
            query.Preference, sw.ElapsedMilliseconds);

        // 5️⃣ Check path found
        if (!prev.ContainsKey(query.ToStationId))
            return TransportErrors.Route.NoRoutesFound;

        // 6️⃣ Reconstruct path from destination → source → reverse
        var path = ReconstructPath(query.ToStationId, prev, prevEdge);

        // 7️⃣ Build response steps
        var (steps, totalFare, staticDuration) = BuildSteps(path, stations);

        // 8️⃣ Try Google Maps for live duration + polyline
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

    // ── Graph Builder ─────────────────────────────────────────────────────────

    private Dictionary<Guid, List<Edge>> BuildGraph(
        IReadOnlyList<TransportRoute> routes,
        RoutePreference preference)
    {
        // Pre-size to avoid reallocations — most stations have ~4 outgoing edges
        var graph = new Dictionary<Guid, List<Edge>>(routes.Count * 2);
        var prevTypeFrom = new Dictionary<Guid, TransportType>(routes.Count);

        foreach (var route in routes)
        {
            // GetOrAdd pattern — single lookup instead of ContainsKey + indexer
            if (!graph.TryGetValue(route.FromStationId, out var edges))
            {
                edges = new List<Edge>(4);
                graph[route.FromStationId] = edges;
            }

            if (!graph.ContainsKey(route.ToStationId))
                graph[route.ToStationId] = new List<Edge>(4);

            // Pass previous transport type for accurate transfer detection
            prevTypeFrom.TryGetValue(route.FromStationId, out var prevType);
            var weight = weightCalculator.Calculate(route, preference, prevType);

            edges.Add(new Edge(route.ToStationId, weight, route));
            prevTypeFrom[route.FromStationId] = route.TransportType;
        }

        return graph;
    }

    // ── Dijkstra ──────────────────────────────────────────────────────────────

    private static (Dictionary<Guid, Guid> Prev, Dictionary<Guid, TransportRoute> PrevEdge)
        RunDijkstra(
            Dictionary<Guid, List<Edge>> graph,
            Guid startId,
            Guid destinationId)
    {
        var dist = new Dictionary<Guid, double>(graph.Count);
        var prev = new Dictionary<Guid, Guid>(graph.Count);
        var prevEdge = new Dictionary<Guid, TransportRoute>(graph.Count);

        // ✅ visited HashSet — prevents re-processing already-settled nodes
        var visited = new HashSet<Guid>(graph.Count);

        var pq = new PriorityQueue<Guid, double>();

        foreach (var node in graph.Keys)
            dist[node] = double.MaxValue;

        dist[startId] = 0;
        pq.Enqueue(startId, 0);

        while (pq.Count > 0)
        {
            var current = pq.Dequeue();

            // ✅ Early exit — destination is settled, no need to explore further
            if (current == destinationId)
                break;

            // ✅ Skip stale entries — node already processed with a better path
            if (!visited.Add(current))
                continue;

            if (!graph.TryGetValue(current, out var neighbors))
                continue;

            var currentCost = dist.GetValueOrDefault(current, double.MaxValue);

            foreach (var edge in neighbors)
            {
                // Skip already-settled neighbors
                if (visited.Contains(edge.To))
                    continue;

                var newCost = currentCost + edge.Weight;

                // ✅ Only enqueue when we found a strictly better path
                if (newCost < dist.GetValueOrDefault(edge.To, double.MaxValue))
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
        catch (OperationCanceledException)
        {
            logger.LogWarning(
                "Google Maps request cancelled for {From}→{To}.",
                from.Name, to.Name);
            return null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Google Maps failed for {From}→{To}. Falling back to static duration.",
                from.Name, to.Name);
            return null;
        }
    }

    private sealed record Edge(Guid To, double Weight, TransportRoute Route);
}