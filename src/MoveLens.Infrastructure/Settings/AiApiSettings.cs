namespace MoveLens.Infrastructure.Settings;

public sealed class AiApiSettings
{
    public const string SectionName = "AiApiSettings";
    public string BaseUrl { get; init; } = string.Empty;
}