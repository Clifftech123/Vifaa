using Azure.Storage.Queues;

namespace Vifaa.Queues;

/// <summary>
/// Azure Queue Storage client implementation that wraps the Azure.Storage.Queues SDK.
/// Provides simplified access to Azure Queue Storage operations including queue management and message handling.
/// <para>
/// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/queues/storage-queues-introduction">Azure Queue Storage Overview</see>
/// </para>
/// <para>
/// SDK Reference: <see href="https://learn.microsoft.com/en-us/dotnet/api/azure.storage.queues">Azure.Storage.Queues Namespace</see>
/// </para>
/// </summary>

public partial class QueueClient : IQueueClient {
    private readonly QueueServiceClient _queueServiceClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="QueueClient"/> class.
    /// <para>
    /// Supports multiple authentication methods:
    /// - Connection string (recommended for development)
    /// - Trusted HTTPS service URI with account credentials
    /// - Account name and key (for explicit credential scenarios)
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/queues/storage-dotnet-how-to-use-queues">Use Azure Queue Storage with .NET</see>
    /// </para>
    /// </summary>
    /// <param name="options">Configuration options for connecting to Azure Queue Storage.</param>
    /// <param name="retry">Optional. Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when required options are invalid or missing.</exception>
    public QueueClient(StorageOptions options, RetryOptions retry = null) {
        _queueServiceClient = StorageClientFactory.Create(StorageService.Queue, options, retry, new QueueClientOptions(),
            fromConnectionString: static (connectionString, clientOptions) => new QueueServiceClient(connectionString, clientOptions),
            fromSasToken: static (endpoint, sasCredential, clientOptions) => new QueueServiceClient(endpoint, sasCredential, clientOptions),
            fromAccountKey: static (endpoint, accountName, accountKey, clientOptions) =>
                new QueueServiceClient(endpoint, new Azure.Storage.StorageSharedKeyCredential(accountName, accountKey), clientOptions));
    }

    /// <summary>Use an SDK client configured by the application, including managed identity.</summary>
    public static QueueClient FromClient(QueueServiceClient client) => new QueueClient(client);

    private QueueClient(QueueServiceClient client) {
        _queueServiceClient = client ?? throw new ArgumentNullException(nameof(client));

    }

    /// <summary>
    /// Disposes the QueueClient instance.
    /// <para>
    /// Note: QueueServiceClient does not implement IDisposable, so this method has no implementation.
    /// It exists to satisfy the IQueueClient interface contract.
    /// </para>
    /// </summary>
    public void Dispose() {
        // QueueServiceClient doesn't implement IDisposable, so nothing to dispose
    }
}
