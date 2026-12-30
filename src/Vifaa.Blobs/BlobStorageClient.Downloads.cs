namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <summary>
    /// The <see cref="OpenReadBlobAsync"/> operation opens a stream for reading a blob, without loading it into
    /// memory first. The stream is read forward only, straight from Azure.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> of the content, or <c>null</c> if the blob does not exist. Dispose it when you are done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<Stream?> OpenReadBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var failure = $"Failed to read blob '{blobName}' from container '{containerName}'.";
        var response = await StorageRequestExecutor.ExecuteOrNullAsync(
            () => blob.DownloadStreamingAsync(cancellationToken: cancellationToken),
            BlobErrorCode.BlobNotFound.ToString(), failure, cancellationToken).ConfigureAwait(false);
        return response == null ? null : new StorageReadStream(response.Value.Content, failure);
    }

    /// <summary>
    /// The <see cref="DownloadBlobAsBytesAsync"/> operation downloads the whole content of a blob into memory.
    /// For large blobs, use <see cref="OpenReadBlobAsync"/> or <see cref="DownloadBlobToFileAsync"/>.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="byte"/> array of the content, or <c>null</c> if the blob does not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<byte[]?> DownloadBlobAsBytesAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var response = await StorageRequestExecutor.ExecuteOrNullAsync(
            () => blob.DownloadContentAsync(cancellationToken),
            BlobErrorCode.BlobNotFound.ToString(),
            $"Failed to download blob '{blobName}' from container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return response?.Value.Content.ToArray();
    }

    /// <summary>
    /// The <see cref="DownloadBlobToFileAsync"/> operation downloads a blob to a local file. The download goes
    /// to a temporary file first, so a failure never leaves a half-written file behind.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="filePath">
    /// Where to save the file. The folder has to exist.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="IOException">
    /// The file already exists and <paramref name="overwrite"/> is <c>false</c>, or it cannot be written.
    /// </exception>
    public async Task DownloadBlobToFileAsync(string containerName, string blobName, string filePath, bool overwrite = true, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        Guard.NotBlank(filePath, nameof(filePath));

        // Download beside the target first, so a failure never leaves a half-written file in its place.
        var destination = Path.GetFullPath(filePath);
        var staging = Path.Combine(Path.GetDirectoryName(destination)!, Path.GetRandomFileName());
        try {
            using (var output = new FileStream(staging, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true)) {
                await StorageRequestExecutor.ExecuteAsync(
                    () => blob.DownloadToAsync(output, cancellationToken),
                    $"Failed to download blob '{blobName}' from container '{containerName}'.", cancellationToken).ConfigureAwait(false);
            }
            cancellationToken.ThrowIfCancellationRequested();
            if (overwrite && File.Exists(destination)) File.Replace(staging, destination, null);
            else File.Move(staging, destination);
        }
        finally {
            File.Delete(staging);
        }
    }
}
