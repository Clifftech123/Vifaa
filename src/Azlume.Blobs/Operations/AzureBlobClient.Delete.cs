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
    /// Deletes a blob if it exists.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the blob was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> DeleteBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            var response = await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
            return response.Value;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to delete blob '{blobName}' from container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
