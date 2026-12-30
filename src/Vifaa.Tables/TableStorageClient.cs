using Azure.Core;

namespace Vifaa.Tables;

/// <summary>The <see cref="ITableStorageClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>
/// <para>One instance is safe to share between threads, so register it as a singleton.</para>
/// <para>The class is split into one file per feature.</para>
/// </remarks>
public partial class TableStorageClient : ITableStorageClient {
    private readonly TableServiceClient _serviceClient;

    /// <summary>Connects with a connection string, an account key or a SAS token.</summary>
    /// <param name="options">The storage account to connect to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public TableStorageClient(StorageOptions options, VifaaRetryOptions? retry = null) {
        _serviceClient = StorageClientFactory.Create(StorageService.Table, options, retry, new TableClientOptions(),
            fromConnectionString: static (connectionString, clientOptions) => new TableServiceClient(connectionString, clientOptions),
            fromSasToken: static (endpoint, sasCredential, clientOptions) => new TableServiceClient(endpoint, sasCredential, clientOptions),
            fromAccountKey: static (endpoint, accountName, accountKey, clientOptions) =>
                new TableServiceClient(endpoint, new TableSharedKeyCredential(accountName, accountKey), clientOptions));
    }

    private TableStorageClient(TableServiceClient serviceClient) =>
        _serviceClient = serviceClient ?? throw new ArgumentNullException(nameof(serviceClient));

    // Used by the registration, for an account name without a secret and a credential from Vifaa.Identity.
    internal static TableStorageClient FromCredential(StorageOptions options, VifaaRetryOptions? retry, TokenCredential credential) =>
        new(StorageClientFactory.CreateWithCredential(StorageService.Table, options, retry, credential, new TableClientOptions(),
            static (endpoint, tokenCredential, clientOptions) => new TableServiceClient(endpoint, tokenCredential, clientOptions)));

    /// <summary>Wraps an Azure SDK client that the application configured, for example with managed identity.</summary>
    /// <param name="serviceClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="serviceClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="serviceClient"/> is null.</exception>
    public static TableStorageClient FromClient(TableServiceClient serviceClient) => new TableStorageClient(serviceClient);

    // Every entity method gets its SDK client here, so names are checked the same way everywhere.
    private TableClient GetTable(string tableName) {
        Guard.TableName(tableName, nameof(tableName));
        return _serviceClient.GetTableClient(tableName);
    }
}
