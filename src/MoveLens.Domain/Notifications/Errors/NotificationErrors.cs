using MoveLens.Domain.Common.Results;

namespace MoveLens.Domain.Notifications.Errors;

public static class NotificationErrors
{
    public static Error InvalidUser =>
        Error.Validation("Notification.InvalidUser", "A valid user ID is required.");

    public static Error TitleRequired =>
        Error.Validation("Notification.TitleRequired", "Notification title is required.");

    public static Error BodyRequired =>
        Error.Validation("Notification.BodyRequired", "Notification body is required.");

    public static Error NotFound(Guid id) =>
        Error.NotFound("Notification.NotFound", $"Notification '{id}' was not found.");
}