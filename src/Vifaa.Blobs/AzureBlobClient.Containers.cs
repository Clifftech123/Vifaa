using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azure;

namespace Vifaa.Blobs;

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

        Guard.NotBlank(containerName, nameof(containerName));

        try {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var response = await containerClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
            return response.Value;

        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to delete container '{containerName}'.");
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
        Guard.NotBlank(containerName, nameof(containerName));

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);

        try {
            var properties = await containerClient.GetPropertiesAsync(cancellationToken: cancellationToken);
            return new Dictionary<string, string>(properties.Value.Metadata, StringComparer.OrdinalIgnoreCase);
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to get metadata for container '{containerName}'.");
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
        Guard.NotBlank(containerName, nameof(containerName));

        if (metadata == null) {
            throw new ArgumentNullException(nameof(metadata));
        }

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);

        try {
            await containerClient.SetMetadataAsync(metadata, cancellationToken: cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to set metadata for container '{containerName}'.");
        }
    }

    /// <summary>
    /// Lists all blob containers in the storage account.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of container names.</returns>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<string>> ListContainersAsync(CancellationToken cancellationToken = default) {
        var containers = new List<string>();
        await foreach (var container in _blobServiceClient.GetBlobContainersAsync(cancellationToken: cancellationToken)) {
            containers.Add(container.Name);
        }
        return containers;
    }

    /// <summary>
    /// Checks if a blob container exists.
    /// </summary>
    /// <param name="containerName">The name of the container to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the container exists; otherwise, false.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> ContainerExistsAsync(string containerName, CancellationToken cancellationToken = default) {

        Guard.NotBlank(containerName, nameof(containerName));

        try {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            return await containerClient.ExistsAsync(cancellationToken);
        }
        catch (RequestFailedException ex) {

            throw StorageErrors.From(ex, $"Failed to check if container '{containerName}' exists.");
        }

    }

    /// <summary>
    /// Creates a container if it does not already exist.
    /// </summary>
    /// <param name="containerName">The name of the container to create.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the container was created; false if it already existed.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> CreateContainerIfNotExistsAsync(string containerName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));

        try {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var response = await containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            return response != null;
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to create container '{containerName}'.");
        }
    }

    /// <summary>
    /// Gets container properties and metadata.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The container properties including metadata.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IDictionary<string, string>> GetContainerPropertiesAsync(string containerName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);

        try {
            var properties = await containerClient.GetPropertiesAsync(cancellationToken: cancellationToken);
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
                ["ETag"] = properties.Value.ETag.ToString(),
                ["LastModified"] = properties.Value.LastModified.ToString("O"),
                ["LeaseStatus"] = properties.Value.LeaseStatus.ToString(),
                ["LeaseState"] = properties.Value.LeaseState.ToString(),
                ["HasImmutabilityPolicy"] = properties.Value.HasImmutabilityPolicy.ToString(),
                ["HasLegalHold"] = properties.Value.HasLegalHold.ToString()
            };

            foreach (var metadata in properties.Value.Metadata) {
                result[metadata.Key] = metadata.Value;
            }

            return result;
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to get properties for container '{containerName}'.");
        }
    }
}
