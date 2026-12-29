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
    /// Moves a blob from one location to another (copy then delete source).
    /// </summary>
    /// <param name="sourceContainer">The source container name.</param>
    /// <param name="sourceBlobName">The source blob name.</param>
    /// <param name="destinationContainer">The destination container name.</param>
    /// <param name="destinationBlobName">The destination blob name.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task MoveBlobAsync(string sourceContainer, string sourceBlobName, string destinationContainer, string destinationBlobName, CancellationToken cancellationToken = default) {
        await CopyBlobAsync(sourceContainer, sourceBlobName, destinationContainer, destinationBlobName, cancellationToken);
        await DeleteBlobAsync(sourceContainer, sourceBlobName, cancellationToken);
    }

    /// <summary>
    /// Renames a blob within the same container.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="oldBlobName">The current blob name.</param>
    /// <param name="newBlobName">The new blob name.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task RenameBlobAsync(string containerName, string oldBlobName, string newBlobName, CancellationToken cancellationToken = default) {
        await CopyBlobAsync(containerName, oldBlobName, containerName, newBlobName, cancellationToken);
        await DeleteBlobAsync(containerName, oldBlobName, cancellationToken);
    }

    /// <summary>
    /// Copies a blob from one location to another within the same storage account.
    /// </summary>
    /// <param name="sourceContainer">The source container name.</param>
    /// <param name="sourceBlobName">The source blob name.</param>
    /// <param name="destinationContainer">The destination container name.</param>
    /// <param name="destinationBlobName">The destination blob name.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task CopyBlobAsync(string sourceContainer, string sourceBlobName, string destinationContainer, string destinationBlobName, CancellationToken cancellationToken = default) {
        ValidateContainerName(sourceContainer);
        ValidateBlobName(sourceBlobName);
        ValidateContainerName(destinationContainer);
        ValidateBlobName(destinationBlobName);

        var sourceContainerClient = _blobServiceClient.GetBlobContainerClient(sourceContainer);
        var sourceBlobClient = sourceContainerClient.GetBlobClient(sourceBlobName);

        var destinationContainerClient = _blobServiceClient.GetBlobContainerClient(destinationContainer);
        var destinationBlobClient = destinationContainerClient.GetBlobClient(destinationBlobName);

        try {
            await destinationBlobClient.StartCopyFromUriAsync(sourceBlobClient.Uri);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to copy blob '{sourceBlobName}' from container '{sourceContainer}' to '{destinationBlobName}' in container '{destinationContainer}'.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
