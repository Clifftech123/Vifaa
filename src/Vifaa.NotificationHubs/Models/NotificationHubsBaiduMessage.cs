namespace Vifaa.NotificationHubs.Models;

/// <summary>A native notification for Android devices in China, through Baidu Cloud Push.</summary>
public sealed class NotificationHubsBaiduMessage : NotificationHubsPushMessage {
    /// <summary>Creates the message from a Baidu payload.</summary>
    /// <param name="payload">The JSON message, such as <c>{"title":"Hello","description":"World"}</c>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="payload"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="payload"/> is empty.</exception>
    public NotificationHubsBaiduMessage(string payload) {
        if (payload == null) throw new ArgumentNullException(nameof(payload));
        Guard.NotBlank(payload, nameof(payload));
        Payload = payload;
    }

    /// <summary>The JSON that is sent.</summary>
    public string Payload { get; }
}
