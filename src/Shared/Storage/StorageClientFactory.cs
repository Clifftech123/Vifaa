#nullable enable
using System;
using Azure;
using Azure.Core;

namespace Vifaa;

/// <summary>
/// Creates an Azure SDK storage client from <see cref="StorageOptions"/>. The Blob, Queue, Table and File
/// SDKs have separate client types, so each caller says how to construct its own.
/// </summary>
internal static class StorageClientFactory {
    /// <summary>Creates the client using whichever sign-in method the settings provide.</summary>
    /// <param name="service">The storage service to connect to.</param>
    /// <param name="storage">The storage account settings.</param>
    /// <param name="retry">The retry settings. The defaults are used when this is null.</param>
    /// <param name="clientOptions">The Azure SDK options for the new client.</param>
    /// <param name="fromConnectionString">Constructs the client from a connection string.</param>
    /// <param name="fromSasToken">Constructs the client from an address and a SAS token.</param>
    /// <param name="fromAccountKey">Constructs the client from an address, an account name and its key.</param>
    /// <exception cref="ArgumentNullException"><paramref name="storage"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    internal static TClient Create<TClient, TClientOptions>(
        StorageService service,
        StorageOptions storage,
        VifaaRetryOptions? retry,
        TClientOptions clientOptions,
        Func<string, TClientOptions, TClient> fromConnectionString,
        Func<Uri, AzureSasCredential, TClientOptions, TClient> fromSasToken,
        Func<Uri, string, string, TClientOptions, TClient> fromAccountKey)
        where TClientOptions : ClientOptions {
        if (storage == null) throw new ArgumentNullException(nameof(storage));
        storage.Validate();
        clientOptions.ApplyRetry(retry ?? VifaaRetryOptions.Default);

        // A connection string carries its own address and credential.
        if (!string.IsNullOrWhiteSpace(storage.ConnectionString))
            return fromConnectionString(storage.ConnectionString!, clientOptions);

        var endpoint = storage.ServiceUri ?? GetDefaultEndpoint(storage.AccountName!, service);

        return string.IsNullOrWhiteSpace(storage.SasToken)
            ? fromAccountKey(endpoint, storage.AccountName!, storage.AccountKey!, clientOptions)
            : fromSasToken(endpoint, new AzureSasCredential(storage.SasToken!.TrimStart('?')), clientOptions);
    }

    private static Uri GetDefaultEndpoint(string accountName, StorageService service) =>
        new Uri($"https://{accountName}.{service.ToString().ToLowerInvariant()}.core.windows.net");
}
