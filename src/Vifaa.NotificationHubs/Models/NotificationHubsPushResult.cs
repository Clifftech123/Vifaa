namespace Vifaa.NotificationHubs.Models;

/// <summary>
/// What Notification Hubs answered when it accepted a notification. Accepted is not delivered: the hub
/// processes the notification afterwards, and answers the same way when no device has the tags.
/// </summary>
public sealed class NotificationHubsPushResult {
    /// <summary>Creates a result, for example in a test of code that sends notifications.</summary>
    /// <param name="notificationId">The identifier of the notification, or null.</param>
    /// <param name="trackingId">The identifier of the request, or null.</param>
    public NotificationHubsPushResult(string? notificationId, string? trackingId) {
        NotificationId = notificationId;
        TrackingId = trackingId;
    }

    /// <summary>
    /// The identifier of the notification, for its telemetry. Only a Standard namespace returns one; it is
    /// <c>null</c> otherwise.
    /// </summary>
    public string? NotificationId { get; }

    /// <summary>The identifier of the request, to quote to Azure support.</summary>
    public string? TrackingId { get; }
}
