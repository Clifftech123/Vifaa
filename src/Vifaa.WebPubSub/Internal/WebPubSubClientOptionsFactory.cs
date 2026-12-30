namespace Vifaa.WebPubSub.Internal;

/// <summary>Builds the SDK options from the Vifaa retry settings.</summary>
internal static class WebPubSubClientOptionsFactory {
    internal static WebPubSubServiceClientOptions Create(VifaaRetryOptions retry) {
        var options = new WebPubSubServiceClientOptions();
        if (retry.Enabled) {
            retry.Validate();
            // A very long wait cannot be timed and would end in an error, so the limits are capped.
            retry = new VifaaRetryOptions {
                MaxRetryAttempts = Math.Min(retry.MaxRetryAttempts, 100),
                InitialDelay = Capped(retry.InitialDelay),
                MaxDelay = Capped(retry.MaxDelay)
            };
        }

        options.ApplyRetry(retry);
        return options;
    }

    private static TimeSpan Capped(TimeSpan delay) =>
        delay > TimeSpan.FromMinutes(5) ? TimeSpan.FromMinutes(5) : delay;
}
