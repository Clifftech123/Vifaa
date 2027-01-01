namespace Vifaa.NotificationHubs.Models;

/// <summary>A notification that the hub will send later.</summary>
public sealed class NotificationHubsScheduledNotification {
    /// <summary>The id to cancel it with.</summary>
    public string ScheduledNotificationId { get; set; } = string.Empty;

    /// <summary>When it will be sent.</summary>
    public DateTimeOffset ScheduledTime { get; set; }

    /// <summary>The id of the request, for Microsoft support.</summary>
    public string? TrackingId { get; set; }
}
