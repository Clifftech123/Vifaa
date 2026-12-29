using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azure;

namespace Vifaa.Blobs;

public partial class AzureBlobClient {
    /// <summary>
    /// Deletes a blob if it exists.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the blob was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> DeleteBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            var response = await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
            return response.Value;
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to delete blob '{blobName}' from container '{containerName}'.");
        }
    }

    /// <summary>
    /// Deletes multiple blobs in a container.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobNames">The collection of blob names to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A comma-separated list of successfully deleted blob names.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<string> DeleteBlobsAsync(string containerName, IEnumerable<string> blobNames, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var deleted = new List<string>();

        try {
            foreach (var name in blobNames) {
                var blobClient = containerClient.GetBlobClient(name);
                var response = await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
                if (response.Value) {
                    deleted.Add(name);
                }
            }

            // Return a comma-separated list of deleted blobs
            return string.Join(", ", deleted);
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to delete blobs '{string.Join(", ", blobNames)}' from container '{containerName}'.");
        }

    }
}
