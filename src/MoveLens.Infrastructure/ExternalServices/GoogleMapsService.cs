// ملف: Infrastructure/ExternalServices/GoogleMapsService.cs
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Services;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MoveLens.Infrastructure.ExternalServices;

public sealed class GoogleMapsService(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<GoogleMapsService> logger)
    : IMapService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly string _apiKey =
        configuration["GoogleMaps:ApiKey"]
        ?? throw new InvalidOperationException("GoogleMaps:ApiKey is missing.");

    public async Task<MapRouteInfo?> GetRouteInfoAsync(
        double originLat, double originLng,
        double destLat, double destLng,
        CancellationToken ct = default)
    {
        var url = "https://maps.googleapis.com/maps/api/directions/json" +
                  $"?origin={originLat},{originLng}" +
                  $"&destination={destLat},{destLng}" +
                  $"&mode=driving" +         // مناسب للمسافة الإجمالية
                  $"&language=en" +
                  $"&units=metric" +
                  $"&key={_apiKey}";

        try
        {
            var response = await httpClient.GetAsync(url, ct);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "Google Maps HTTP error {StatusCode} for ({OriginLat},{OriginLng})→({DestLat},{DestLng})",
                    response.StatusCode, originLat, originLng, destLat, destLng);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync(ct);
            var directions = JsonSerializer.Deserialize<GoogleDirectionsResponse>(json, JsonOptions);

            if (directions?.Status != "OK")
            {
                logger.LogWarning(
                    "Google Maps API status: {Status} for ({OriginLat},{OriginLng})→({DestLat},{DestLng})",
                    directions?.Status ?? "null",
                    originLat, originLng, destLat, destLng);
                return null;
            }

            var leg = directions.Routes?.FirstOrDefault()?.Legs?.FirstOrDefault();
            if (leg is null)
            {
                logger.LogWarning("Google Maps returned no legs.");
                return null;
            }

            return new MapRouteInfo(
                DistanceMeters: leg.Distance.Value,
                DurationSeconds: leg.Duration.Value,
                Polyline: directions.Routes![0].OverviewPolyline.Points);
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Google Maps request timed out or cancelled.");
            return null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error calling Google Maps API.");
            return null;
        }
    }

    private sealed class GoogleDirectionsResponse
    {
        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("routes")]
        public List<GoogleRoute>? Routes { get; set; }
    }

    private sealed class GoogleRoute
    {
        [JsonPropertyName("legs")]
        public List<GoogleLeg>? Legs { get; set; }

        [JsonPropertyName("overview_polyline")]
        public GooglePolyline OverviewPolyline { get; set; } = new();
    }

    private sealed class GoogleLeg
    {
        [JsonPropertyName("distance")]
        public GoogleValue Distance { get; set; } = new();

        [JsonPropertyName("duration")]
        public GoogleValue Duration { get; set; } = new();
    }

    private sealed class GoogleValue
    {
        [JsonPropertyName("value")]
        public int Value { get; set; }
    }

    private sealed class GooglePolyline
    {
        [JsonPropertyName("points")]
        public string Points { get; set; } = string.Empty;
    }
}