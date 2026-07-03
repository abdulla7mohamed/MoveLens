using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Notifications;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MoveLens.Infrastructure.ExternalServices;

public sealed class FirebasePushNotificationService : IPushNotificationService
{
    private readonly HttpClient _httpClient;
    private readonly GoogleCredential _credential;
    private readonly string _projectId;
    private readonly ILogger<FirebasePushNotificationService> _logger;

    private const string FcmV1UrlTemplate = "https://fcm.googleapis.com/v1/projects/{0}/messages:send";

    public FirebasePushNotificationService(
           HttpClient httpClient,
           ILogger<FirebasePushNotificationService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        var serviceAccountPath =
            Environment.GetEnvironmentVariable("Firebase__ServiceAccountPath")
            ?? "Secrets/firebase-service-account.json";

        var fullPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            serviceAccountPath);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException(
                $"Firebase service account file was not found: {fullPath}");

        var serviceAccountJson = File.ReadAllText(fullPath);

#pragma warning disable CS0618
        _credential = GoogleCredential
            .FromFile(fullPath)
            .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");
#pragma warning restore CS0618

        using var doc = JsonDocument.Parse(serviceAccountJson);

        _projectId = doc.RootElement
            .GetProperty("project_id")
            .GetString()
            ?? throw new InvalidOperationException(
                "Firebase project_id is missing.");
    }
    public async Task<bool> SendAsync(
        string deviceToken,
        string title,
        string body,
        Dictionary<string, string>? data = null,
        CancellationToken ct = default)
    {
        try
        {
            var token = await _credential.UnderlyingCredential.GetAccessTokenForRequestAsync(
                cancellationToken: ct);

            var message = new
            {
                message = new
                {
                    token = deviceToken,
                    notification = new { title, body },
                    data = data ?? new Dictionary<string, string>()
                }
            };

            var url = string.Format(FcmV1UrlTemplate, _projectId);
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(message)
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("FCM v1 failed: {StatusCode} -> {Error}", response.StatusCode, errorBody);
                return false;
            }

            _logger.LogInformation("Push notification sent successfully.");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "FCM v1 push failed.");
            return false;
        }
    }
}
