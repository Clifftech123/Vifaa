namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <summary>
    /// The <see cref="DeleteFileAsync"/> operation deletes a file, if it exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file was deleted; <c>false</c> if it did not exist.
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
    public async Task<bool> DeleteFileAsync(string shareName, string filePath, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => file.DeleteIfExistsAsync(LeaseConditions.For(leaseId), cancellationToken),
            $"Failed to delete file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }
}
