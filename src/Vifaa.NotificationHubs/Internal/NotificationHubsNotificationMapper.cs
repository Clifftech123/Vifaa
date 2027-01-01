using System.Globalization;

namespace Vifaa.NotificationHubs.Internal;

/// <summary>Turns a Vifaa message into the SDK's notification.</summary>
internal static class NotificationHubsNotificationMapper {
    internal static Notification ToNotification(NotificationHubsPushMessage message) {
        if (message == null) throw new ArgumentNullException(nameof(message));
        return message switch {
            NotificationHubsFcmV1Message android => new FcmV1Notification(android.Payload),
            NotificationHubsAppleMessage apple => new AppleNotification(apple.Payload, ToApnsHeaders(apple)),
            NotificationHubsWindowsMessage windows => windows.IsRaw
                ? new WindowsNotification(windows.Payload, new Dictionary<string, string> { ["X-WNS-Type"] = "wns/raw" })
                : new WindowsNotification(windows.Payload),
            NotificationHubsBaiduMessage baidu => new BaiduNotification(baidu.Payload),
            NotificationHubsTemplateMessage template =>
                new TemplateNotification(template.Properties.ToDictionary(property => property.Key, property => property.Value)),
            _ => throw new ArgumentException("The message type is not supported.", nameof(message))
        };
    }

    private static Dictionary<string, string> ToApnsHeaders(NotificationHubsAppleMessage message) {
        var headers = new Dictionary<string, string>();
        var priority = message.Priority;

        if (message.PushType is { } pushType) {
            headers["apns-push-type"] = pushType switch {
                NotificationHubsApplePushType.Alert => "alert",
                NotificationHubsApplePushType.Background => "background",
                _ => throw new ArgumentException("The push type is not supported.", nameof(message))
            };
            if (pushType == NotificationHubsApplePushType.Background) {
                // Apple does not deliver a background notification at any other priority.
                if (priority == NotificationHubsApplePriority.Immediate)
                    throw new ArgumentException("A background notification cannot have immediate priority.", nameof(message));
                priority = NotificationHubsApplePriority.PowerSaving;
            }
        }

        if (priority is { } value) {
            if (value is not (NotificationHubsApplePriority.Immediate or NotificationHubsApplePriority.PowerSaving))
                throw new ArgumentException("The priority is not supported.", nameof(message));
            headers["apns-priority"] = ((int)value).ToString(CultureInfo.InvariantCulture);
        }

        if (message.ExpiresOn is { } expiresOn) {
            var seconds = expiresOn.ToUnixTimeSeconds();
            // The SDK reads the header as a 32-bit number.
            if (seconds < 0 || seconds > int.MaxValue)
                throw new ArgumentException("ExpiresOn must be between 1970 and early 2038.", nameof(message));
            headers["apns-expiration"] = seconds.ToString(CultureInfo.InvariantCulture);
        }

        if (message.CollapseId is { } collapseId) {
            if (string.IsNullOrWhiteSpace(collapseId) || collapseId.Length > 64 || collapseId.Any(character => character < ' ' || character > '~'))
                throw new ArgumentException("CollapseId takes up to 64 printable ASCII characters.", nameof(message));
            headers["apns-collapse-id"] = collapseId;
        }

        return headers;
    }
}
