namespace Vifaa.NotificationHubs.Internal;

/// <summary>Builds the SDK settings.</summary>
internal static class NotificationHubsSettingsFactory {
    internal static NotificationHubSettings Create(VifaaRetryOptions retry) {
        if (retry.Enabled) retry.Validate();

        // Sending is the only request. A repeated one could deliver the same notification twice.
        var settings = new NotificationHubSettings();
        settings.RetryOptions.MaxRetries = 0;
        return settings;
    }
}
