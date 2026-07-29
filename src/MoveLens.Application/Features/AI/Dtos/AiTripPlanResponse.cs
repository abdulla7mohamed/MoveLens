using MoveLens.Domain.Entertainment.Enums;
using System.Text.Json.Serialization;

namespace MoveLens.Application.Features.Ai.Dtos;


public sealed record AiTripPlanRequest(
    string City,
    decimal Budget,
    OutingMood Mood);


public sealed record AiRouteRequest(string From, string To);
public sealed record AiTripPlanResponse
{
    [JsonPropertyName("trip_name")]
    public string TripName { get; init; } = string.Empty;

    [JsonPropertyName("total_duration")]
    public string TotalDuration { get; init; } = string.Empty;

    [JsonPropertyName("estimated_total_cost_egp")]
    public decimal EstimatedTotalCost { get; init; }

    [JsonPropertyName("places")]
    public List<AiPlaceDto> Places { get; init; } = new();
}

public sealed record AiPlaceDto
{
    [JsonPropertyName("visit_order")]
    public int VisitOrder { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("lat")]
    public double Latitude { get; init; }

    [JsonPropertyName("lon")]
    public double Longitude { get; init; }

    [JsonPropertyName("rating")]
    public double? Rating { get; init; }

    [JsonPropertyName("opening_hours")]
    public string? OpeningHours { get; init; }

    [JsonPropertyName("estimated_cost_egp")]
    public decimal? EstimatedCost { get; init; }

    [JsonPropertyName("transport_mode")]
    public string? TransportMode { get; init; }

    [JsonPropertyName("arrival_time")]
    public string? ArrivalTime { get; init; }

    [JsonPropertyName("departure_time")]
    public string? DepartureTime { get; init; }

    [JsonPropertyName("google_maps_url")]
    public string? GoogleMapsUrl { get; init; }
}


public sealed record AiRouteResponse(
    string From,
    string To,
    [property: JsonPropertyName("data_source")] string DataSource,
    List<AiRouteCardDto> Routes);

public sealed record AiRouteCardDto(
    string Id,
    string Label,
    string Color,
    [property: JsonPropertyName("cost_egp")] decimal? CostEgp,
    [property: JsonPropertyName("cost_range_egp")] AiRangeDto? CostRangeEgp,
    [property: JsonPropertyName("cost_breakdown")] string? CostBreakdown,
    [property: JsonPropertyName("duration_min_range")] AiRangeDto DurationMinRange,
    [property: JsonPropertyName("transport_summary")] string TransportSummary,
    [property: JsonPropertyName("icon_sequence")] List<string> IconSequence,
    List<AiRouteStepDto> Steps);

public sealed record AiRangeDto(int Min, int Max);

public sealed record AiRouteStepDto(
    string Type,
    string? Mode,
    string Text);