using System;
using Azure.Core;
using Azlume.Core.Domain.Models;

namespace Azlume.Core;

/// <summary>Shared connection and retry policy for SDK-backed storage modules.</summary>
public static class StorageClientConfiguration {
    /// <summary>Build an SDK service client from validated, application-owned configuration.</summary>
    public static TClient Create<TOptions, TClient>(
        StorageOptions options, string service, TOptions sdk,
        Func<string, TOptions, TClient> connection,
        Func<Uri, Azure.AzureSasCredential, TOptions, TClient> sas,
        Func<Uri, string, string, TOptions, TClient> sharedKey) where TOptions : ClientOptions {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        Configure(sdk, options);
        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
            return connection(options.ConnectionString, sdk);

        if (service is not ("blob" or "file" or "table" or "queue"))
            throw new ArgumentException("Unknown storage endpoint.", nameof(service));
        var endpoint = options.ServiceUri ?? new Uri($"https://{options.AccountName}.{service}.core.windows.net");
        return !string.IsNullOrWhiteSpace(options.SasToken)
            ? sas(endpoint, new Azure.AzureSasCredential(options.SasToken.TrimStart('?')), sdk)
            : sharedKey(endpoint, options.AccountName, options.AccountKey, sdk);
    }

    private static void Configure(ClientOptions client, StorageOptions settings) {
        var retry = settings.RetryOptions;
        if (retry == null || !retry.Enabled) {
            client.Retry.MaxRetries = 0;
            return;
        }

        if (retry.MaxRetryAttempts < 0 || retry.InitialDelay < TimeSpan.Zero || retry.MaxDelay < retry.InitialDelay)
            throw new ArgumentException("Invalid storage retry limits.", nameof(settings));

        client.Retry.Mode = RetryMode.Exponential;
        client.Retry.MaxRetries = retry.MaxRetryAttempts;
        client.Retry.Delay = retry.InitialDelay;
        client.Retry.MaxDelay = retry.MaxDelay;
    }
}
