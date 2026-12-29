using System;
using Azure.Storage.Blobs;
using Vifaa.Blobs.Internal;

namespace Vifaa.Blobs;

/// <summary>
/// Azure Blob Storage client implementation
/// This wraps the Azure.Storage.Blobs library
/// </summary>

public partial class AzureBlobClient : IBlobClient {
    private readonly BlobServiceClient _blobServiceClient;

    private readonly BlobSasTokenGenerator _sasTokenGenerator;

    /// <summary>
    /// Initializes a new instance of the <see cref="AzureBlobClient"/> class.
    /// </summary>
    /// <param name="options">Configuration options for connecting to Azure Blob Storage. Supports connection string, service URI, or account name/key authentication.</param>
    /// <param name="retry">Optional. Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when required options are invalid or missing.</exception>
    public AzureBlobClient(StorageOptions options, RetryOptions retry = null) {
        _blobServiceClient = StorageClientFactory.Create(options, retry, "blob", new BlobClientOptions(),
            static (connection, sdk) => new BlobServiceClient(connection, sdk),
            static (uri, sas, sdk) => new BlobServiceClient(uri, sas, sdk),
            static (uri, account, key, sdk) => new BlobServiceClient(uri, new Azure.Storage.StorageSharedKeyCredential(account, key), sdk));
        _sasTokenGenerator = new BlobSasTokenGenerator(options.AccountName, options.AccountKey);
    }

    /// <summary>Use an SDK client configured by the application, including managed identity.</summary>
    public static AzureBlobClient FromClient(BlobServiceClient client) => new AzureBlobClient(client);

    private AzureBlobClient(BlobServiceClient client) {
        _blobServiceClient = client ?? throw new ArgumentNullException(nameof(client));
        _sasTokenGenerator = new BlobSasTokenGenerator(null, null);
    }

    /// <summary>
    /// Disposes the resources used by this client.
    /// </summary>
    /// <remarks>
    /// The BlobServiceClient does not implement IDisposable, so this method is a no-op.
    /// It's included to satisfy the IDisposable interface requirement.
    /// </remarks>
    public void Dispose() {
        // BlobServiceClient does not require disposal
        // This method is implemented to satisfy the IDisposable interface
    }
}
