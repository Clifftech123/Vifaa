namespace Vifaa.ServiceBus.Internal;

/// <summary>Builds the SDK options from the Vifaa retry settings.</summary>
internal static class ServiceBusClientOptionsFactory {
    internal static ServiceBusClientOptions Create(VifaaRetryOptions retry) {
        var options = new ServiceBusClientOptions();
        if (!retry.Enabled) {
            options.RetryOptions.MaxRetries = 0;
            return options;
        }

        retry.Validate();
        options.RetryOptions.Mode = ServiceBusRetryMode.Exponential;
        // Service Bus accepts at most 100 retries, and a delay of at least a millisecond and at most 5 minutes.
        options.RetryOptions.MaxRetries = Math.Min(retry.MaxRetryAttempts, 100);
        options.RetryOptions.Delay = Between(retry.InitialDelay);
        options.RetryOptions.MaxDelay = Between(retry.MaxDelay);
        return options;
    }

    private static TimeSpan Between(TimeSpan delay) {
        var milliseconds = Math.Min(Math.Max(delay.TotalMilliseconds, 1), TimeSpan.FromMinutes(5).TotalMilliseconds);
        return TimeSpan.FromMilliseconds(milliseconds);
    }
}
