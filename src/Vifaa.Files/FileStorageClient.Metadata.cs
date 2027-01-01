namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <summary>
    /// The <see cref="GetFileMetadataAsync"/> operation reads the metadata of a file.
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
    /// A dictionary of the name and value pairs. Keys ignore case.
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
    public async Task<IDictionary<string, string>> GetFileMetadataAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => file.GetPropertiesAsync(cancellationToken: cancellationToken),
            $"Failed to get the metadata of file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, string>(response.Value.Metadata, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The <see cref="SetFileMetadataAsync"/> operation replaces the metadata of a file.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="metadata">
    /// The new name and value pairs. They replace all of the old ones.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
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
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task SetFileMetadataAsync(string shareName, string filePath, IDictionary<string, string> metadata, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        if (metadata == null) throw new ArgumentNullException(nameof(metadata));
        await StorageRequestExecutor.ExecuteAsync(
            () => file.SetMetadataAsync(metadata, LeaseConditions.For(leaseId), cancellationToken),
            $"Failed to set the metadata of file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }
}
