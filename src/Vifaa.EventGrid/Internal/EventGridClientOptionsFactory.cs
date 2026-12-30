namespace Vifaa.EventGrid.Internal;

/// <summary>Builds the SDK options from the Vifaa retry settings.</summary>
internal static class EventGridClientOptionsFactory {
    internal static EventGridPublisherClientOptions Create(VifaaRetryOptions retry) {
        var options = new EventGridPublisherClientOptions();
        options.ApplyRetry(retry.Enabled ? retry.WithinSdkLimits() : retry);
        return options;
    }
}
