using System;
using Azure.Core;

namespace Vifaa;

/// <summary>Shared connection and retry policy for SDK-backed storage modules.</summary>
internal static class StorageClientFactory {
    /// <summary>Build an SDK service client from validated, application-owned configuration.</summary>
    public static TClient Create<TOptions, TClient>(
        StorageOptions options, RetryOptions retry, string service, TOptions sdk,
        Func<string, TOptions, TClient> connection,
        Func<Uri, Azure.AzureSasCredential, TOptions, TClient> sas,
        Func<Uri, string, string, TOptions, TClient> sharedKey) where TOptions : ClientOptions {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        ConfigureRetries(sdk, retry ?? RetryOptions.Default);
        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
            return connection(options.ConnectionString, sdk);

        if (service is not ("blob" or "file" or "table" or "queue"))
            throw new ArgumentException("Unknown storage endpoint.", nameof(service));
        var endpoint = options.ServiceUri ?? new Uri($"https://{options.AccountName}.{service}.core.windows.net");
        return !string.IsNullOrWhiteSpace(options.SasToken)
            ? sas(endpoint, new Azure.AzureSasCredential(options.SasToken.TrimStart('?')), sdk)
            : sharedKey(endpoint, options.AccountName, options.AccountKey, sdk);
    }

    private static void ConfigureRetries(ClientOptions client, RetryOptions retry) {
        if (!retry.Enabled) {
            client.Retry.MaxRetries = 0;
            return;
        }
        retry.Validate();
        client.Retry.Mode = RetryMode.Exponential;
        client.Retry.MaxRetries = retry.MaxRetryAttempts;
        client.Retry.Delay = retry.InitialDelay;
        client.Retry.MaxDelay = retry.MaxDelay;
    }
}
