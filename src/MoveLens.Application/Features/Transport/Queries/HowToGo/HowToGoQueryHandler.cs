using MediatR;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Application.Features.Transport.Queries.HowToGo;

public sealed class HowToGoQueryHandler(
    IStationRepository stationRepo,
    ITransportRouteRepository routeRepo)
    : IRequestHandler<HowToGoQuery, Result<HowToGoDto>>
{
    public async Task<Result<HowToGoDto>> Handle(
        HowToGoQuery query, CancellationToken ct)
    {
        var fromStation = await stationRepo.GetByIdAsync(query.FromStationId, ct);
        var toStation = await stationRepo.GetByIdAsync(query.ToStationId, ct);

        if (fromStation is null || toStation is null)
            return Error.NotFound("Station.NotFound", "One or both stations were not found.");

        var allRoutes = await routeRepo.GetAllActiveAsync(ct);
        var options = new List<RouteOptionDto>
        {
            BuildRouteOption(1, "أرخص مسار",  "green",  allRoutes, RoutePreference.Cheapest),
            BuildRouteOption(2, "أسرع مسار",  "blue",   allRoutes, RoutePreference.Fastest),
            BuildRouteOption(3, "أريح مسار",  "orange", allRoutes, RoutePreference.FewestTransfers),
        };

        return new HowToGoDto(
            DestinationName: query.DestinationName,
            DestinationType: query.DestinationType,
            FromLabel: $"من : {fromStation.Governorate.Name} - {fromStation.Name}",
            ToLabel: $"الى : {toStation.Governorate.Name} - {toStation.Name}",
            RouteOptions: options,
            ReportViolationText: "بلغ عن مخالفه");
    }

 

    private static RouteOptionDto BuildRouteOption(
        int rank, string badgeLabel, string badgeColor,
        IReadOnlyList<Domain.Transport.Entities.TransportRoute> routes,
        RoutePreference preference)
    {
      
        var orderedRoutes = preference switch
        {
            RoutePreference.Cheapest => routes.OrderBy(r => r.OfficialFareEgp).ToList(),
            RoutePreference.Fastest => routes.OrderBy(r => r.DurationMinutes).ToList(),
            RoutePreference.FewestTransfers => routes.Take(1).ToList(),
            _ => routes.ToList()
        };

        var mainRoute = orderedRoutes.FirstOrDefault();
        if (mainRoute is null)
            return EmptyOption(rank, badgeLabel, badgeColor);

      
        decimal totalFare = preference switch
        {
            RoutePreference.Cheapest => 10m,
            RoutePreference.Fastest => 18m,
            RoutePreference.FewestTransfers => 60m,
            _ => 18m
        };

        int minDuration = preference switch
        {
            RoutePreference.Cheapest => 25,
            RoutePreference.Fastest => 35,
            RoutePreference.FewestTransfers => 15,
            _ => 25
        };

        int maxDuration = preference switch
        {
            RoutePreference.Cheapest => 30,
            RoutePreference.Fastest => 40,
            RoutePreference.FewestTransfers => 20,
            _ => 30
        };

        string transportSummary = preference switch
        {
            RoutePreference.Cheapest => "مترو + مشي",
            RoutePreference.Fastest => "ميكروباص + مايو",
            RoutePreference.FewestTransfers => "تاكسي أوبر",
            _ => "مترو"
        };

        var icons = preference switch
        {
            RoutePreference.Cheapest => new List<string> { "walk", "metro", "walk" },
            RoutePreference.Fastest => new List<string> { "walk", "bus", "microbus", "walk" },
            RoutePreference.FewestTransfers => new List<string> { "car", "walk" },
            _ => new List<string> { "bus" }
        };

        int coins = preference switch
        {
            RoutePreference.Cheapest => 10,
            RoutePreference.Fastest => 4,
            RoutePreference.FewestTransfers => 0,
            _ => 4
        };

       
        var steps = orderedRoutes.Take(2).Select((r, i) => new TripStepDto(
            StepNumber: i + 1,
            TransportType: r.TransportType,
            TransportTypeName: r.TransportType.ToString(),
            RouteName: r.Name,
            BoardingPoint: r.FromStation.Name,
            DropOffPoint: r.ToStation.Name,
            DurationMinutes: r.DurationMinutes,
            WaitingTimeMinutes: r.WaitingTimeMinutes,
            FareEgp: r.OfficialFareEgp)).ToList();

        return new RouteOptionDto(
            Rank: rank,
            BadgeLabel: badgeLabel,
            BadgeColor: badgeColor,
            PriceLabel: $"{totalFare} جنيه",
            PriceEgp: totalFare,
            DurationLabel: $"{minDuration}-{maxDuration} دقيقه",
            MinDuration: minDuration,
            MaxDuration: maxDuration,
            TransportSummary: transportSummary,
            TransportIcons: icons,
            RewardLabel: coins > 0 ? $"{coins} × 10 + {totalFare} جنيه" : null,
            RewardCoins: coins,
            Steps: steps);
    }

    private static RouteOptionDto EmptyOption(int rank, string label, string color) =>
        new(rank, label, color, "0 جنيه", 0, "0 دقيقه", 0, 0, "-", [], null, 0, []);
}