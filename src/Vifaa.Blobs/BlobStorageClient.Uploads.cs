namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <summary>
    /// The <see cref="UploadBlobAsync(string, string, Stream, string, bool, string, CancellationToken)"/> operation
    /// uploads the content of a stream to a blob. With <paramref name="overwrite"/> set to <c>false</c>, an
    /// existing blob is left untouched and the upload fails.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="content">
    /// The data to upload, read from its current position. The stream is left open.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobUploadResult"/> with the ETag of the stored blob.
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
    public async Task<BlobUploadResult> UploadBlobAsync(string containerName, string blobName, Stream content, string? contentType = null, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        if (content == null) throw new ArgumentNullException(nameof(content));

        var options = new BlobUploadOptions();
        if (!overwrite || leaseId != null)
            options.Conditions = new BlobRequestConditions { IfNoneMatch = overwrite ? null : ETag.All, LeaseId = leaseId };
        if (!string.IsNullOrWhiteSpace(contentType)) options.HttpHeaders = new BlobHttpHeaders { ContentType = contentType };

        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.UploadAsync(content, options, cancellationToken),
            $"Failed to upload blob '{blobName}' to container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return new BlobUploadResult {
            ETag = response.Value.ETag.ToString(),
            LastModified = response.Value.LastModified
        };
    }

    /// <summary>
    /// The <see cref="UploadBlobAsync(string, string, byte[], string, bool, string, CancellationToken)"/> operation
    /// uploads an array of bytes to a blob. With <paramref name="overwrite"/> set to <c>false</c>, an existing
    /// blob is left untouched and the upload fails.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="content">
    /// The bytes to upload.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobUploadResult"/> with the ETag of the stored blob.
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
    public async Task<BlobUploadResult> UploadBlobAsync(string containerName, string blobName, byte[] content, string? contentType = null, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default) {
        if (content == null) throw new ArgumentNullException(nameof(content));
        using var stream = new MemoryStream(content, writable: false);
        return await UploadBlobAsync(containerName, blobName, stream, contentType, overwrite, leaseId, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="UploadBlobFromFileAsync"/> operation uploads a local file to a blob. The file is read as
    /// it is sent, so large files do not have to fit in memory.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="filePath">
    /// The path of the local file.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobUploadResult"/> with the ETag of the stored blob.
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
    /// <exception cref="FileNotFoundException">
    /// The local file does not exist.
    /// </exception>
    public async Task<BlobUploadResult> UploadBlobFromFileAsync(string containerName, string blobName, string filePath, string? contentType = null, bool overwrite = true, CancellationToken cancellationToken = default) {
        Guard.NotBlank(filePath, nameof(filePath));
        using var file = File.OpenRead(filePath);
        return await UploadBlobAsync(containerName, blobName, file, contentType, overwrite, cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="UploadBlobsFromFilesAsync"/> operation uploads several local files, one blob at a time.
    /// The upload stops at the first failure. Blobs uploaded before it stay in the container, and the exception
    /// lists them.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="filePathsByBlobName">
    /// The blobs to create: each key is a blob name and each value is the path of a local file.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the names of the blobs that were uploaded.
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
    public async Task<IReadOnlyList<string>> UploadBlobsFromFilesAsync(string containerName, IReadOnlyDictionary<string, string> filePathsByBlobName, bool overwrite = true, CancellationToken cancellationToken = default) {
        _ = GetContainer(containerName);
        if (filePathsByBlobName == null) throw new ArgumentNullException(nameof(filePathsByBlobName));
        // Check every entry before uploading, so bad input does not leave a batch half done.
        foreach (var file in filePathsByBlobName) {
            Guard.BlobName(file.Key, nameof(filePathsByBlobName));
            Guard.NotBlank(file.Value, nameof(filePathsByBlobName));
        }

        var uploaded = new List<string>();
        try {
            foreach (var file in filePathsByBlobName) {
                await UploadBlobFromFileAsync(containerName, file.Key, file.Value, overwrite: overwrite, cancellationToken: cancellationToken).ConfigureAwait(false);
                uploaded.Add(file.Key);
            }
            return uploaded;
        }
        catch (Exception error) when (error is AzureStorageException or IOException or UnauthorizedAccessException) {
            var cause = error as AzureStorageException;
            throw new AzureStorageException(
                $"Uploaded {uploaded.Count} of {filePathsByBlobName.Count} blobs to container '{containerName}' before a failure. Uploaded: {string.Join(", ", uploaded)}",
                cause?.ErrorCode, cause?.StatusCode, error);
        }
    }
}
