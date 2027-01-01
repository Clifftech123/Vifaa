namespace Vifaa.NotificationHubs.Models;

/// <summary>A native notification for Windows apps, through the Windows Push Notification Services (WNS).</summary>
public sealed class NotificationHubsWindowsMessage : NotificationHubsPushMessage {
    /// <summary>Creates the message from a WNS payload.</summary>
    /// <param name="payload">
    /// The XML of a toast, tile or badge, such as <c>&lt;toast&gt;&lt;visual&gt;...&lt;/visual&gt;&lt;/toast&gt;</c>,
    /// or the content of a raw notification.
    /// </param>
    /// <param name="isRaw">Optional. <c>true</c> for a raw notification, which the app handles itself.</param>
    /// <exception cref="ArgumentNullException"><paramref name="payload"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="payload"/> is empty.</exception>
    public NotificationHubsWindowsMessage(string payload, bool isRaw = false) {
        if (payload == null) throw new ArgumentNullException(nameof(payload));
        Guard.NotBlank(payload, nameof(payload));
        Payload = payload;
        IsRaw = isRaw;
    }

    /// <summary>The content that is sent.</summary>
    public string Payload { get; }

    /// <summary>Whether it is a raw notification.</summary>
    public bool IsRaw { get; }
}
