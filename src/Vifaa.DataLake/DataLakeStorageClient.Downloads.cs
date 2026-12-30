namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    /// <summary>
    /// The <see cref="OpenReadFileAsync"/> operation opens a stream for reading a file, without loading it into
    /// memory first. The stream is read forward only, straight from Azure. A failure while you read it throws
    /// the same <see cref="AzureStorageException"/>.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> of the content, or <c>null</c> if there is no file at the path. Dispose it when
    /// you are done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<Stream?> OpenReadFileAsync(string fileSystemName, string filePath, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        var failure = $"Failed to read file '{filePath}' from file system '{fileSystemName}'.";
        try {
            var response = await StorageRequestExecutor.ExecuteAsync(
                () => file.ReadStreamingAsync(cancellationToken), failure, cancellationToken).ConfigureAwait(false);
            // Azure answers a read of a directory with an empty body, which would look like an empty file.
            if (IsDirectory(response.Value.Details.Metadata)) {
                response.Value.Content.Dispose();
                return null;
            }
            return new StorageReadStream(response.Value.Content, failure);
        }
        catch (AzureStorageException error) when (IsMissingPath(error)) {
            return null;
        }
    }

    /// <summary>
    /// The <see cref="DownloadFileAsBytesAsync"/> operation downloads a whole file into memory. For large
    /// files, use <see cref="OpenReadFileAsync"/>.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="byte"/> array of the content, or <c>null</c> if there is no file at the path.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<byte[]?> DownloadFileAsBytesAsync(string fileSystemName, string filePath, CancellationToken cancellationToken = default) {
        using var content = await OpenReadFileAsync(fileSystemName, filePath, cancellationToken).ConfigureAwait(false);
        if (content == null) return null;

        using var buffer = new MemoryStream();
        // The stream reports its own failures.
        await content.CopyToAsync(buffer, 81920, cancellationToken).ConfigureAwait(false);
        return buffer.ToArray();
    }

    private static bool IsDirectory(IDictionary<string, string>? metadata) =>
        metadata != null && metadata.TryGetValue("hdi_isfolder", out var value) && string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    // The SDK reads through the blob address and writes through the Data Lake one, and each has its own code.
    private static bool IsMissingPath(AzureStorageException error) => error.ErrorCode is "BlobNotFound" or PathNotFound;
}
