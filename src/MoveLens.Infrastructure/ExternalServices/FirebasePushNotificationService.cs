using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces.Notifications;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace MoveLens.Infrastructure.ExternalServices
{
    public sealed class FirebasePushNotificationService(
        HttpClient httpClient,
        ILogger<FirebasePushNotificationService> logger)
        : IPushNotificationService
    {
        private const string FcmUrl = "https://fcm.googleapis.com/fcm/send";

        public async Task<bool> SendAsync(
            string deviceToken,
            string title,
            string body,
            Dictionary<string, string>? data = null,
            CancellationToken ct = default)
        {
            var payload = new
            {
                to = deviceToken,
                notification = new { title, body },
                data = data ?? new Dictionary<string, string>()
            };

            try
            {
                var response = await httpClient.PostAsJsonAsync(FcmUrl, payload, ct);

                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning(
                        "FCM push failed — Status: {Status}", response.StatusCode);
                    return false;
                }

                logger.LogInformation("Push notification sent to device.");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "FCM push notification failed.");
                return false;
            }
        }
    }
}
