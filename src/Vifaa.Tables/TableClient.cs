using Azure.Data.Tables;

namespace Vifaa.Tables;

/// <summary>
/// Azure Table Storage client implementation that wraps the Azure.Data.Tables SDK.
/// Provides simplified access to Azure Table Storage operations including table management and entity CRUD operations.
/// <para>
/// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/tables/table-storage-overview">Azure Table Storage Overview</see>
/// </para>
/// <para>
/// SDK Reference: <see href="https://learn.microsoft.com/en-us/dotnet/api/azure.data.tables">Azure.Data.Tables Namespace</see>
/// </para>
/// </summary>

public partial class TableClient : ITableClient {
    private readonly TableServiceClient _tableServiceClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TableClient"/> class.
    /// <para>
    /// Supports multiple authentication methods:
    /// - Connection string (recommended for development)
    /// - Trusted HTTPS service URI with account credentials
    /// - Account name and key (for explicit credential scenarios)
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/tables/table-storage-how-to-use-dotnet">Use Azure Table Storage with .NET</see>
    /// </para>
    /// </summary>
    /// <param name="options">Configuration options for connecting to Azure Table Storage.</param>
    /// <param name="retry">Optional. Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when required options are invalid or missing.</exception>
    public TableClient(StorageOptions options, VifaaRetryOptions retry = null) {
        _tableServiceClient = StorageClientFactory.Create(StorageService.Table, options, retry, new TableClientOptions(),
            fromConnectionString: static (connectionString, clientOptions) => new TableServiceClient(connectionString, clientOptions),
            fromSasToken: static (endpoint, sasCredential, clientOptions) => new TableServiceClient(endpoint, sasCredential, clientOptions),
            fromAccountKey: static (endpoint, accountName, accountKey, clientOptions) =>
                new TableServiceClient(endpoint, new TableSharedKeyCredential(accountName, accountKey), clientOptions));
    }

    /// <summary>Use an SDK client configured by the application, including managed identity.</summary>
    public static TableClient FromClient(TableServiceClient client) => new TableClient(client);

    private TableClient(TableServiceClient client) {
        _tableServiceClient = client ?? throw new ArgumentNullException(nameof(client));

    }

    /// <summary>
    /// Disposes the TableClient instance.
    /// <para>
    /// Note: TableServiceClient does not implement IDisposable, so this method has no implementation.
    /// It exists to satisfy the ITableClient interface contract.
    /// </para>
    /// </summary>
    public void Dispose() {
        // TableServiceClient doesn't implement IDisposable, so nothing to dispose
    }
}
