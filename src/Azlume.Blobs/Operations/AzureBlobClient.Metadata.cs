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
    /// Gets metadata from a blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The blob metadata as a dictionary.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IDictionary<string, string>> GetBlobMetadataAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            var properties = await blobClient.GetPropertiesAsync(cancellationToken: cancellationToken);
            return new Dictionary<string, string>(properties.Value.Metadata, StringComparer.OrdinalIgnoreCase);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to get metadata for blob '{blobName}' in container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Sets the access tier of a blob (Hot, Cool, or Archive).
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="accessTier">The access tier to set (Hot, Cool, Archive).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task SetBlobAccessTierAsync(string containerName, string blobName, string accessTier, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        if (string.IsNullOrWhiteSpace(accessTier)) {
            throw new ArgumentException("Access tier cannot be null or empty.", nameof(accessTier));
        }

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            await blobClient.SetAccessTierAsync(new Azure.Storage.Blobs.Models.AccessTier(accessTier), cancellationToken: cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to set access tier '{accessTier}' for blob '{blobName}' in container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Sets the content type of a blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="contentType">The new content type (MIME type).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task SetBlobContentTypeAsync(string containerName, string blobName, string contentType, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        if (string.IsNullOrWhiteSpace(contentType)) {
            throw new ArgumentException("Content type cannot be null or empty.", nameof(contentType));
        }

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            var properties = await blobClient.GetPropertiesAsync(cancellationToken: cancellationToken);
            var headers = new Azure.Storage.Blobs.Models.BlobHttpHeaders {
                ContentType = contentType,
                ContentEncoding = properties.Value.ContentEncoding,
                ContentLanguage = properties.Value.ContentLanguage,
                ContentDisposition = properties.Value.ContentDisposition,
                CacheControl = properties.Value.CacheControl
            };
            await blobClient.SetHttpHeadersAsync(headers, cancellationToken: cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to set content type for blob '{blobName}' in container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Sets metadata on a blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="metadata">The metadata key-value pairs to set.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="metadata"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task SetBlobMetadataAsync(string containerName, string blobName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        if (metadata == null) {
            throw new ArgumentNullException(nameof(metadata));
        }

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            await blobClient.SetMetadataAsync(metadata, cancellationToken: cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to set metadata for blob '{blobName}' in container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
