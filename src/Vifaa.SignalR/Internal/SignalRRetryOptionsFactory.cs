namespace Vifaa.SignalR.Internal;

/// <summary>Turns the Vifaa retry settings into the SDK's.</summary>
internal static class SignalRRetryOptionsFactory {
    /// <summary>Returns null when retries are off, which is how the SDK turns them off.</summary>
    internal static ServiceManagerRetryOptions? Create(VifaaRetryOptions retry) {
        if (!retry.Enabled) return null;

        retry.Validate();
        // The SDK multiplies the delay as a whole number and overflows on large values, so all three are limited.
        return new ServiceManagerRetryOptions {
            Mode = ServiceManagerRetryMode.Exponential,
            MaxRetries = Math.Min(retry.MaxRetryAttempts, 100),
            Delay = Limit(retry.InitialDelay),
            MaxDelay = Limit(retry.MaxDelay)
        };
    }

    private static TimeSpan Limit(TimeSpan delay) =>
        delay > TimeSpan.FromMinutes(5) ? TimeSpan.FromMinutes(5) : delay;
}
