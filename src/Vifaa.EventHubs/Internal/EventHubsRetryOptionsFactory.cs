namespace Vifaa.EventHubs.Internal;

/// <summary>Builds the SDK's retry options from the Vifaa retry settings.</summary>
internal static class EventHubsRetryOptionsFactory {
    internal static EventHubsRetryOptions Create(VifaaRetryOptions retry) {
        if (!retry.Enabled) return new EventHubsRetryOptions { MaximumRetries = 0 };

        retry = retry.WithinSdkLimits();
        return new EventHubsRetryOptions {
            Mode = EventHubsRetryMode.Exponential,
            MaximumRetries = retry.MaxRetryAttempts,
            Delay = retry.InitialDelay,
            MaximumDelay = retry.MaxDelay
        };
    }
}
