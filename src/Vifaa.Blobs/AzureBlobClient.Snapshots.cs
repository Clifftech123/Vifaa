using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azure;

namespace Vifaa.Blobs;

public partial class AzureBlobClient {
    /// <summary>
    /// Creates a snapshot of an existing blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The snapshot identifier.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<string> CreateBlobSnapshotAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            var response = await blobClient.CreateSnapshotAsync(cancellationToken: cancellationToken);
            return response.Value.Snapshot;
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to create snapshot for blob '{blobName}' in container '{containerName}'.");
        }
    }

    /// <summary>
    /// Lists all snapshots of a blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of snapshot identifiers.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<string>> ListBlobSnapshotsAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var snapshots = new List<string>();

        try {
            await foreach (var blobItem in containerClient.GetBlobsAsync(
                prefix: blobName,
                states: Azure.Storage.Blobs.Models.BlobStates.Snapshots,
                cancellationToken: cancellationToken)) {
                if (blobItem.Name == blobName && blobItem.Snapshot != null) {
                    snapshots.Add(blobItem.Snapshot);
                }
            }
            return snapshots;
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to list snapshots for blob '{blobName}' in container '{containerName}'.");
        }
    }
}
