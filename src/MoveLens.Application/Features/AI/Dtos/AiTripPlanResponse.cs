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


// Full pass-through of the routing agent's response: 3 cards (cheapest/fastest/comfort)
// with every field the mobile UI renders. Field names are pinned with JsonPropertyName so
// they match the agent's JSON on the way in and the app's contract on the way out.
public sealed record AiRouteResponse
{
    [JsonPropertyName("from")]
    public string From { get; init; } = string.Empty;

    [JsonPropertyName("to")]
    public string To { get; init; } = string.Empty;

    [JsonPropertyName("data_source")]
    public string DataSource { get; init; } = string.Empty;

    [JsonPropertyName("routes")]
    public List<AiRouteCardDto> Routes { get; init; } = new();
}

public sealed record AiRouteCardDto
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("label")]
    public string Label { get; init; } = string.Empty;

    [JsonPropertyName("color")]
    public string Color { get; init; } = string.Empty;

    [JsonPropertyName("cost_egp")]
    public int? CostEgp { get; init; }

    [JsonPropertyName("cost_range_egp")]
    public AiCostRangeDto? CostRangeEgp { get; init; }

    [JsonPropertyName("cost_breakdown")]
    public string? CostBreakdown { get; init; }

    [JsonPropertyName("duration_min_range")]
    public AiDurationRangeDto DurationMinRange { get; init; } = new();

    [JsonPropertyName("transport_summary")]
    public string TransportSummary { get; init; } = string.Empty;

    [JsonPropertyName("icon_sequence")]
    public List<string> IconSequence { get; init; } = new();

    [JsonPropertyName("steps")]
    public List<AiRouteStepDto> Steps { get; init; } = new();
}

public sealed record AiCostRangeDto
{
    [JsonPropertyName("min")]
    public int Min { get; init; }

    [JsonPropertyName("max")]
    public int Max { get; init; }
}

public sealed record AiDurationRangeDto
{
    [JsonPropertyName("min")]
    public int Min { get; init; }

    [JsonPropertyName("max")]
    public int Max { get; init; }
}

public sealed record AiRouteStepDto
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("mode")]
    public string? Mode { get; init; }

    [JsonPropertyName("duration_min")]
    public int? DurationMin { get; init; }

    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;
}