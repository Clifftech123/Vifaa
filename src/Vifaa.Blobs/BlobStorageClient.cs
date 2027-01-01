using Azure.Core;
using Azure.Storage;

namespace Vifaa.Blobs;

/// <summary>The <see cref="IBlobStorageClient"/> implementation, built on the official <c>Azure.Storage.Blobs</c> SDK.</summary>
/// <remarks>
/// <para>One instance is safe to share between threads, so register it as a singleton.</para>
/// <para>The class is split into one file per feature, such as <c>BlobStorageClient.Uploads.cs</c>.</para>
/// </remarks>
public partial class BlobStorageClient : IBlobStorageClient {
    private readonly BlobServiceClient _serviceClient;

    /// <summary>Connects with a connection string, an account key or a SAS token.</summary>
    /// <param name="options">The storage account to connect to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public BlobStorageClient(StorageOptions options, VifaaRetryOptions? retry = null) {
        _serviceClient = StorageClientFactory.Create(StorageService.Blob, options, retry, new BlobClientOptions(),
            fromConnectionString: static (connectionString, clientOptions) => new BlobServiceClient(connectionString, clientOptions),
            fromSasToken: static (endpoint, sasCredential, clientOptions) => new BlobServiceClient(endpoint, sasCredential, clientOptions),
            fromAccountKey: static (endpoint, accountName, accountKey, clientOptions) =>
                new BlobServiceClient(endpoint, new StorageSharedKeyCredential(accountName, accountKey), clientOptions));
    }

    private BlobStorageClient(BlobServiceClient serviceClient) =>
        _serviceClient = serviceClient ?? throw new ArgumentNullException(nameof(serviceClient));

    // Used by the registration, for an account name without a secret and a credential from Vifaa.Identity.
    internal static BlobStorageClient FromCredential(StorageOptions options, VifaaRetryOptions? retry, TokenCredential credential) =>
        new(StorageClientFactory.CreateWithCredential(StorageService.Blob, options, retry, credential, new BlobClientOptions(),
            static (endpoint, tokenCredential, clientOptions) => new BlobServiceClient(endpoint, tokenCredential, clientOptions)));

    /// <summary>Wraps an Azure SDK client that the application configured, for example with managed identity.</summary>
    /// <param name="serviceClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="serviceClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="serviceClient"/> is null.</exception>
    public static BlobStorageClient FromClient(BlobServiceClient serviceClient) => new BlobStorageClient(serviceClient);

    // Every method gets its SDK client through these two, so names are checked the same way everywhere.
    private BlobContainerClient GetContainer(string containerName) {
        // Azure creates these containers itself, and their names do not follow the usual rules.
        if (containerName != "$root" && containerName != "$web" && containerName != "$logs" && containerName != "$blobchangefeed")
            Guard.ResourceName(containerName, nameof(containerName));
        return _serviceClient.GetBlobContainerClient(containerName);
    }

    private BlobClient GetBlob(string containerName, string blobName) {
        var container = GetContainer(containerName);
        Guard.BlobName(blobName, nameof(blobName));
        return container.GetBlobClient(blobName);
    }

    private BlockBlobClient GetBlockBlob(string containerName, string blobName) {
        var container = GetContainer(containerName);
        Guard.BlobName(blobName, nameof(blobName));
        return container.GetBlockBlobClient(blobName);
    }

    private AppendBlobClient GetAppendBlob(string containerName, string blobName) {
        var container = GetContainer(containerName);
        Guard.BlobName(blobName, nameof(blobName));
        return container.GetAppendBlobClient(blobName);
    }

    private PageBlobClient GetPageBlob(string containerName, string blobName) {
        var container = GetContainer(containerName);
        Guard.BlobName(blobName, nameof(blobName));
        return container.GetPageBlobClient(blobName);
    }
}
