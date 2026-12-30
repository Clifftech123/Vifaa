namespace Vifaa.NotificationHubs.Models;

/// <summary>How soon APNs delivers a notification.</summary>
public enum NotificationHubsApplePriority {
    /// <summary>APNs priority 5: deliver with regard to the battery of the device. Required for background notifications.</summary>
    PowerSaving = 5,

    /// <summary>APNs priority 10: deliver at once.</summary>
    Immediate = 10
}
