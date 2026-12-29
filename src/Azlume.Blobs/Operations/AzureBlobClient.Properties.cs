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

public partial class AzureBlobClient {
    /// <summary>
    /// Gets a blob with its properties and metadata.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The blob item with properties and metadata.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<BlobItem> GetBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        return await GetBlobPropertiesAsync(containerName, blobName, cancellationToken);
    }

    /// <summary>
    /// Gets the URI of a blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <returns>The URI of the blob.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    public Task<Uri> GetBlobUriAsync(string containerName, string blobName) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        return Task.FromResult(blobClient.Uri);
    }

    /// <summary>
    /// Gets the URL of a blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <returns>The URL of the blob.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    public Task<string> GetBlobUrlAsync(string containerName, string blobName) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        return Task.FromResult(blobClient.Uri.ToString());
    }

    /// <summary>
    /// Maps Azure SDK BlobItem to custom BlobItem model.
    /// </summary>
    private static BlobItem MapToBlobItem(Azure.Storage.Blobs.Models.BlobItem blobItem, string containerName) {
        return new BlobItem {
            Name = blobItem.Name,
            Container = containerName,
            Size = blobItem.Properties.ContentLength.GetValueOrDefault(),
            ContentType = blobItem.Properties.ContentType,
            ContentMD5 = blobItem.Properties.ContentHash != null ? Convert.ToBase64String(blobItem.Properties.ContentHash) : null,
            CreatedOn = blobItem.Properties.CreatedOn,
            LastModified = blobItem.Properties.LastModified,
            ETag = blobItem.Properties.ETag?.ToString(),
            Metadata = blobItem.Metadata?.ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.OrdinalIgnoreCase) ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
            IsDirectory = false,
            BlobType = blobItem.Properties.BlobType?.ToString()
        };
    }
}
