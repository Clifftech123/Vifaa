using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Azlume.Core;
using Azlume.Core.Domain.Models;
using BlobSasPermissions = Azure.Storage.Sas.BlobSasPermissions;

namespace Azlume.Blobs;

/// <summary>
/// Azure Blob Storage client implementation
/// This wraps the Azure.Storage.Blobs library
/// </summary>

public partial class AzureBlobClient : IBlobClient {
    private readonly BlobServiceClient _blobServiceClient;

    private readonly StorageOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="AzureBlobClient"/> class.
    /// </summary>
    /// <param name="options">Configuration options for connecting to Azure Blob Storage. Supports connection string, service URI, or account name/key authentication.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when required options are invalid or missing.</exception>
    public AzureBlobClient(StorageOptions options) {
        _blobServiceClient = StorageClientConfiguration.Create(options, "blob", new BlobClientOptions(),
            static (connection, sdk) => new BlobServiceClient(connection, sdk),
            static (uri, sas, sdk) => new BlobServiceClient(uri, sas, sdk),
            static (uri, account, key, sdk) => new BlobServiceClient(uri, new Azure.Storage.StorageSharedKeyCredential(account, key), sdk));
        _options = options;
    }

    /// <summary>Use an SDK client configured by the application, including managed identity.</summary>
    public static AzureBlobClient FromClient(BlobServiceClient client) => new AzureBlobClient(client);

    private AzureBlobClient(BlobServiceClient client) {
        _blobServiceClient = client ?? throw new ArgumentNullException(nameof(client));
        _options = new StorageOptions();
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
