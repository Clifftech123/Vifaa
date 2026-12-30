namespace Vifaa.NotificationHubs.Models;

/// <summary>A native notification for Apple devices, sent through Apple Push Notification service (APNs).</summary>
/// <remarks>
/// Set <see cref="PushType"/> only when the hub uses token-based authentication for APNs. A hub with a
/// certificate cannot send that header. Notification Hubs infers the push type when it is not set.
/// </remarks>
public sealed class NotificationHubsAppleMessage : NotificationHubsPushMessage {
    /// <summary>Creates the message from an APNs payload.</summary>
    /// <param name="payload">
    /// A JSON object, such as <c>{"aps":{"alert":"Hello"}}</c>.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="payload"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="payload"/> is not a JSON object.</exception>
    public NotificationHubsAppleMessage(string payload) {
        NotificationHubsPayloads.RequireObject(payload, nameof(payload));
        Payload = payload;
    }

    /// <summary>The JSON that is sent.</summary>
    public string Payload { get; }

    /// <summary>
    /// Optional. The <c>apns-push-type</c> header. <see cref="NotificationHubsApplePushType.Background"/> also
    /// sends the priority <see cref="NotificationHubsApplePriority.PowerSaving"/>, which Apple requires.
    /// </summary>
    public NotificationHubsApplePushType? PushType { get; set; }

    /// <summary>Optional. The <c>apns-priority</c> header. APNs uses immediate delivery when it is not set.</summary>
    public NotificationHubsApplePriority? Priority { get; set; }

    /// <summary>
    /// Optional. The <c>apns-expiration</c> header: after this time APNs no longer tries to deliver. It must be
    /// between 1970 and early 2038.
    /// </summary>
    public DateTimeOffset? ExpiresOn { get; set; }

    /// <summary>
    /// Optional. The <c>apns-collapse-id</c> header: notifications with the same value are shown as one. Use
    /// printable ASCII characters.
    /// </summary>
    public string? CollapseId { get; set; }
}
