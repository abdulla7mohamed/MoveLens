using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Domain.Transport.Entities;
using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Application.Features.Transport.Services;

/// <summary>
/// Calculates Dijkstra edge weights based on route preference.
/// Lives in Application layer — pure logic, no infrastructure dependencies.
/// </summary>
public sealed class RouteWeightCalculator : IRouteWeightCalculator
{
    private const double TransferPenalty = 5.0; // minutes penalty per transfer in Balanced mode

    public double Calculate(
        TransportRoute route,
        RoutePreference preference,
        TransportType? previousType)
    {
        return preference switch
        {
            RoutePreference.Fastest =>
                route.DurationMinutes + route.WaitingTimeMinutes,

            RoutePreference.Cheapest =>
                (double)route.OfficialFareEgp,

            // ✅ Fix: actual transfer = TransportType change, not constant 1
            RoutePreference.FewestTransfers =>
                previousType.HasValue && previousType.Value != route.TransportType
                    ? 1.0
                    : 0.0,

            RoutePreference.Balanced =>
                route.DurationMinutes
                + route.WaitingTimeMinutes
                + (previousType.HasValue && previousType.Value != route.TransportType
                    ? TransferPenalty
                    : 0.0),

            _ => route.DurationMinutes
        };
    }
}
