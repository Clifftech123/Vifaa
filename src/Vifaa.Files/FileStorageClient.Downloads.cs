namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <summary>
    /// The <see cref="OpenReadFileAsync"/> operation opens a file for reading, without loading it into memory.
    /// Reading the stream sends more requests. Errors from those come from the Azure SDK, including when the file changes while you read.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> of the content, or <c>null</c> if the file does not exist. Dispose it when you
    /// are done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<Stream?> OpenReadFileAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        try {
            return await StorageRequestExecutor.ExecuteAsync(
                () => file.OpenReadAsync(new ShareFileOpenReadOptions(allowModifications: false), cancellationToken),
                $"Failed to open file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        }
        catch (AzureStorageException error) when (IsMissing(error)) {
            return null;
        }
    }

    /// <summary>
    /// The <see cref="DownloadFileAsBytesAsync"/> operation downloads a whole file into memory.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="byte"/> array of the content, or <c>null</c> if the file does not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<byte[]?> DownloadFileAsBytesAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        using var content = await OpenReadFileAsync(shareName, filePath, cancellationToken).ConfigureAwait(false);
        if (content == null) return null;

        using var buffer = new MemoryStream();
        var failure = $"Failed to download file '{filePath}' from share '{shareName}'.";
        try {
            await StorageRequestExecutor.ExecuteAsync(
                async () => {
                    await content.CopyToAsync(buffer, 81920, cancellationToken).ConfigureAwait(false);
                    return buffer.Length;
                },
                failure, cancellationToken).ConfigureAwait(false);
        }
        catch (ShareFileModifiedException error) {
            throw new AzureStorageException($"{failure} The file changed while it was being read.", error);
        }
        return buffer.ToArray();
    }

    private static bool IsMissing(AzureStorageException error) =>
        error.ErrorCode == ShareErrorCode.ResourceNotFound.ToString() || error.ErrorCode == ShareErrorCode.ParentNotFound.ToString();
}
