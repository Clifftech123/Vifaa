namespace Vifaa.WebPubSub.Internal;

/// <summary>Builds the SDK options from the Vifaa retry settings.</summary>
internal static class WebPubSubClientOptionsFactory {
    internal static WebPubSubServiceClientOptions Create(VifaaRetryOptions retry) {
        var options = new WebPubSubServiceClientOptions();
        options.ApplyRetry(retry.Enabled ? retry.WithinSdkLimits() : retry);
        return options;
    }
}
