namespace Vifaa.NotificationHubs.Models;

/// <summary>
/// A notification to send. Use <see cref="NotificationHubsFcmV1Message"/>, <see cref="NotificationHubsAppleMessage"/>,
/// <see cref="NotificationHubsWindowsMessage"/>, <see cref="NotificationHubsBaiduMessage"/> or
/// <see cref="NotificationHubsTemplateMessage"/>.
/// </summary>
/// <remarks><see cref="object.ToString"/> gives only the type name, never the content.</remarks>
public abstract class NotificationHubsPushMessage {
    private protected NotificationHubsPushMessage() {
    }
}
