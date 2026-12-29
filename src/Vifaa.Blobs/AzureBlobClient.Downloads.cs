using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azure;

namespace Vifaa.Blobs;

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
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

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
            throw StorageErrors.From(ex, $"Failed to download blob '{blobName}' from container '{containerName}'.");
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
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        Guard.NotBlank(filePath, nameof(filePath));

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
            throw StorageErrors.From(ex, $"Failed to download blob '{blobName}' from container '{containerName}'.");
        }
        finally {
            if (owned) File.Delete(staging);
        }
    }

    /// <summary>
    /// Downloads a blob as a byte array.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The blob content as a byte array, or null if the blob does not exist.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<byte[]> DownloadBlobAsBytesAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        using var stream = await DownloadBlobAsync(containerName, blobName, cancellationToken);
        if (stream == null)
            return null;

        using var memoryStream = new MemoryStream();
#if NETSTANDARD2_0
			await stream.CopyToAsync(memoryStream);
#else
        await stream.CopyToAsync(memoryStream, cancellationToken);
#endif
        return memoryStream.ToArray();
    }
}
