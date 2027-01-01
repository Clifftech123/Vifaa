namespace Vifaa.NotificationHubs.Internal;

/// <summary>Builds the SDK settings.</summary>
internal static class NotificationHubsSettingsFactory {
    internal static NotificationHubSettings Create(VifaaRetryOptions retry) {
        if (retry.Enabled) retry.Validate();

        // A repeated send could deliver the same notification twice, so the sending client never retries.
        var settings = new NotificationHubSettings();
        settings.RetryOptions.MaxRetries = 0;
        return settings;
    }

    // Setting, reading and deleting installations and registrations is safe to repeat.
    internal static NotificationHubSettings CreateWithRetries(VifaaRetryOptions retry) {
        var settings = new NotificationHubSettings();
        if (!retry.Enabled) {
            settings.RetryOptions.MaxRetries = 0;
            return settings;
        }
        retry.Validate();
        settings.RetryOptions.MaxRetries = retry.MaxRetryAttempts;
        settings.RetryOptions.Delay = retry.InitialDelay;
        settings.RetryOptions.MaxDelay = retry.MaxDelay;
        settings.RetryOptions.Mode = NotificationHubRetryMode.Exponential;
        return settings;
    }
}
