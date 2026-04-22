using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MoveLens.Infrastructure.ExternalServices
{

    public sealed class GoogleMapsService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<GoogleMapsService> logger)
        : IMapService
    {
        private readonly string _apiKey =
            configuration["GoogleMaps:ApiKey"]
            ?? throw new InvalidOperationException("GoogleMaps:ApiKey is missing.");

        public async Task<MapRouteInfo?> GetRouteInfoAsync(
            double originLat, double originLng,
            double destLat, double destLng,
            CancellationToken ct = default)
        {
            var url = $"https://maps.googleapis.com/maps/api/directions/json" +
                      $"?origin={originLat},{originLng}" +
                      $"&destination={destLat},{destLng}" +
                      $"&mode=transit&key={_apiKey}";
            try
            {
                var response = await httpClient.GetAsync(url, ct);
                if (!response.IsSuccessStatusCode) return null;

                var json = await response.Content.ReadAsStringAsync(ct);
                var directions = JsonSerializer.Deserialize<GoogleDirectionsResponse>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var leg = directions?.Routes?.FirstOrDefault()?.Legs?.FirstOrDefault();
                if (leg is null) return null;

                return new MapRouteInfo(
                    leg.Distance.Value,
                    leg.Duration.Value,
                    directions!.Routes![0].OverviewPolyline.Points);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Google Maps API call failed");
                return null;
            }
        }

        private sealed class GoogleDirectionsResponse
        {
            public List<GoogleRoute>? Routes { get; set; }
        }
        private sealed class GoogleRoute
        {
            public List<GoogleLeg>? Legs { get; set; }
            public GooglePolyline OverviewPolyline { get; set; } = new();
        }
        private sealed class GoogleLeg
        {
            public GoogleValue Distance { get; set; } = new();
            public GoogleValue Duration { get; set; } = new();
        }
        private sealed class GoogleValue { public int Value { get; set; } }
        private sealed class GooglePolyline { public string Points { get; set; } = string.Empty; }
    }


}
