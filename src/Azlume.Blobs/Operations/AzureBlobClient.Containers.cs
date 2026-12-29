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
    /// Deletes a container if it exists.
    /// </summary>
    /// <param name="containerName">The name of the container to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the container was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> DeleteContainerAsync(string containerName, CancellationToken cancellationToken = default) {

        ValidateContainerName(containerName);

        try {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var response = await containerClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
            return response.Value;

        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to delete container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Gets metadata from a container.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The container metadata as a dictionary.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IDictionary<string, string>> GetContainerMetadataAsync(string containerName, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);

        try {
            var properties = await containerClient.GetPropertiesAsync(cancellationToken: cancellationToken);
            return new Dictionary<string, string>(properties.Value.Metadata, StringComparer.OrdinalIgnoreCase);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to get metadata for container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Sets metadata on a container.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="metadata">The metadata key-value pairs to set.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="metadata"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task SetContainerMetadataAsync(string containerName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);

        if (metadata == null) {
            throw new ArgumentNullException(nameof(metadata));
        }

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);

        try {
            await containerClient.SetMetadataAsync(metadata, cancellationToken: cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to set metadata for container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
