namespace Vifaa.NotificationHubs.Models;

/// <summary>What an Apple notification does on the device. It must match the payload.</summary>
public enum NotificationHubsApplePushType {
    /// <summary>The user sees an alert, hears a sound or sees a badge.</summary>
    Alert,

    /// <summary>The application is woken to do work, and the user sees nothing.</summary>
    Background
}
