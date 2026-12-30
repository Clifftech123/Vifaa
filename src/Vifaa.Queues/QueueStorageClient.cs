using Azure.Core;
using Azure.Storage;

namespace Vifaa.Queues;

/// <summary>The <see cref="IQueueStorageClient"/> implementation, built on the official <c>Azure.Storage.Queues</c> SDK.</summary>
/// <remarks>
/// <para>One instance is safe to share between threads, so register it as a singleton.</para>
/// <para>The class is split into one file per feature, such as <c>QueueStorageClient.Sending.cs</c>.</para>
/// </remarks>
public partial class QueueStorageClient : IQueueStorageClient {
    private readonly QueueServiceClient _serviceClient;

    /// <summary>Connects with a connection string, an account key or a SAS token.</summary>
    /// <param name="options">The storage account to connect to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public QueueStorageClient(StorageOptions options, VifaaRetryOptions? retry = null) {
        _serviceClient = StorageClientFactory.Create(StorageService.Queue, options, retry, new QueueClientOptions(),
            fromConnectionString: static (connectionString, clientOptions) => new QueueServiceClient(connectionString, clientOptions),
            fromSasToken: static (endpoint, sasCredential, clientOptions) => new QueueServiceClient(endpoint, sasCredential, clientOptions),
            fromAccountKey: static (endpoint, accountName, accountKey, clientOptions) =>
                new QueueServiceClient(endpoint, new StorageSharedKeyCredential(accountName, accountKey), clientOptions));
    }

    private QueueStorageClient(QueueServiceClient serviceClient) =>
        _serviceClient = serviceClient ?? throw new ArgumentNullException(nameof(serviceClient));

    // Used by the registration, for an account name without a secret and a credential from Vifaa.Identity.
    internal static QueueStorageClient FromCredential(StorageOptions options, VifaaRetryOptions? retry, TokenCredential credential) =>
        new(StorageClientFactory.CreateWithCredential(StorageService.Queue, options, retry, credential, new QueueClientOptions(),
            static (endpoint, tokenCredential, clientOptions) => new QueueServiceClient(endpoint, tokenCredential, clientOptions)));

    /// <summary>Wraps an Azure SDK client that the application configured, for example with managed identity.</summary>
    /// <param name="serviceClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="serviceClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="serviceClient"/> is null.</exception>
    public static QueueStorageClient FromClient(QueueServiceClient serviceClient) => new QueueStorageClient(serviceClient);

    // Every method gets its SDK client here, so names are checked the same way everywhere.
    private QueueClient GetQueue(string queueName) {
        Guard.ResourceName(queueName, nameof(queueName));
        return _serviceClient.GetQueueClient(queueName);
    }
}
