using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Vifaa.Blobs.Internal;
using Vifaa.Blobs.Models;

namespace Vifaa.Blobs;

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
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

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
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        return Task.FromResult(blobClient.Uri.ToString());
    }

    /// <summary>
    /// Checks if a blob exists in the specified container.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the blob exists; otherwise, false.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> BlobExistsAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {

        // Validate the input to avoid exceptions and unnecessary API calls
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);
        try {
            return await blobClient.ExistsAsync(cancellationToken);

        }
        catch (RequestFailedException ex) {

            throw StorageErrors.From(ex, $"Failed to check if blob '{blobName}' exists in container '{containerName}'.");
        }
    }

    /// <summary>
    /// Gets blob properties including metadata.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The blob properties.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<BlobItem> GetBlobPropertiesAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            var properties = await blobClient.GetPropertiesAsync(cancellationToken: cancellationToken);
            return BlobItemMapper.FromProperties(properties.Value, containerName, blobName);
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to get properties for blob '{blobName}' in container '{containerName}'.");
        }
    }

    /// <summary>
    /// Lists all blobs in a container with optional prefix filter.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="prefix">Optional prefix to filter blobs.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of blob items.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<BlobItem>> ListBlobsAsync(string containerName, string prefix = null, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobs = new List<BlobItem>();

        try {
            await foreach (var blobItem in containerClient.GetBlobsAsync(prefix: prefix, cancellationToken: cancellationToken)) {
                blobs.Add(BlobItemMapper.FromListing(blobItem, containerName));
            }
            return blobs;
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to list blobs in container '{containerName}'.");
        }
    }
}
