namespace MoveLens.Infrastructure.Settings;

public sealed class AiApiSettings
{
    public const string SectionName = "AiApiSettings";

    /// <summary>Base URL of the legacy trip-plan / places AI service.</summary>
    public string BaseUrl { get; init; } = string.Empty;

    /// <summary>Base URL of the routing agent that exposes POST /api/v1/routes/suggest.</summary>
    public string RoutingAgentBaseUrl { get; init; } = string.Empty;

    /// <summary>Bearer key (CLIENT_API_KEY) the routing agent requires for authentication.</summary>
    public string RoutingAgentApiKey { get; init; } = string.Empty;
}