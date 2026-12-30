namespace Vifaa.ServiceBus.Internal;

/// <summary>Builds the SDK options from the Vifaa retry settings.</summary>
internal static class ServiceBusClientOptionsFactory {
    internal static ServiceBusClientOptions Create(VifaaRetryOptions retry) {
        var options = new ServiceBusClientOptions();
        if (!retry.Enabled) {
            options.RetryOptions.MaxRetries = 0;
            return options;
        }

        retry = retry.WithinSdkLimits();
        options.RetryOptions.Mode = ServiceBusRetryMode.Exponential;
        options.RetryOptions.MaxRetries = retry.MaxRetryAttempts;
        options.RetryOptions.Delay = retry.InitialDelay;
        options.RetryOptions.MaxDelay = retry.MaxDelay;
        return options;
    }
}
