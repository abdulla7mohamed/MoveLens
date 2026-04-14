
namespace MoveLens.API.Settings;

public class ApiSettings
{
    public const string SectionName = "ApiSettings";

    public bool EnableRateLimiting { get; set; } = true;
    public int MaxOtpRequestsPerHour { get; set; } = 5;
}