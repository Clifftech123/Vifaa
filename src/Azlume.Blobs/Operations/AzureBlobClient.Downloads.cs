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
    /// Downloads a blob to a stream.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A stream containing the blob content, or null if the blob does not exist.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<Stream> DownloadBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            var response = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);
            var memoryStream = new MemoryStream();
#if NETSTANDARD2_0
                await response.Value.Content.CopyToAsync(memoryStream);
#else
            await response.Value.Content.CopyToAsync(memoryStream, cancellationToken);
#endif
            memoryStream.Position = 0;
            return memoryStream;
        }
        catch (RequestFailedException ex) when (ex.ErrorCode == "BlobNotFound") {
            return null;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to download blob '{blobName}' from container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Downloads a blob to a local file path.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="filePath">The local file path where the blob will be saved.</param>
    /// <param name="overwrite">Whether to overwrite the file if it already exists.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/>, <paramref name="blobName"/>, or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="IOException">Thrown when the file already exists and overwrite is false.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task DownloadBlobToFileAsync(string containerName, string blobName, string filePath, bool overwrite = true, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        if (string.IsNullOrWhiteSpace(filePath)) {
            throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));
        }

        var destination = Path.GetFullPath(filePath);
        var staging = Path.Combine(Path.GetDirectoryName(destination), Path.GetRandomFileName());
        var blobClient = _blobServiceClient.GetBlobContainerClient(containerName).GetBlobClient(blobName);
        var owned = false;
        try {
            using (var output = new FileStream(staging, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true)) {
                owned = true;
                await blobClient.DownloadToAsync(output, cancellationToken);
            }
            cancellationToken.ThrowIfCancellationRequested();
            if (overwrite && File.Exists(destination)) File.Replace(staging, destination, null); else File.Move(staging, destination);
            owned = false;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to download blob '{blobName}' from container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
        finally {
            if (owned) File.Delete(staging);
        }
    }
}
