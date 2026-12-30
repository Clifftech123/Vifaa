namespace Vifaa.NotificationHubs.Models;

/// <summary>A native notification for Android devices, in the Firebase Cloud Messaging (FCM) v1 format.</summary>
public sealed class NotificationHubsFcmV1Message : NotificationHubsPushMessage {
    /// <summary>Creates the message from an FCM v1 payload.</summary>
    /// <param name="payload">
    /// A JSON object with everything under <c>message</c>, such as
    /// <c>{"message":{"notification":{"title":"Hello","body":"World"}}}</c>. Do not put a device token in it:
    /// the tags choose the devices.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="payload"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="payload"/> is not a JSON object with a <c>message</c> object.
    /// </exception>
    public NotificationHubsFcmV1Message(string payload) {
        NotificationHubsPayloads.RequireFcmV1(payload, nameof(payload));
        Payload = payload;
    }

    /// <summary>The JSON that is sent.</summary>
    public string Payload { get; }
}
