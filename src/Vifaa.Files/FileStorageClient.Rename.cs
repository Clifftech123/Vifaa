namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <inheritdoc/>
    public async Task<FileDirectoryDetails> GetDirectoryDetailsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(shareName, directoryPath);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => directory.GetPropertiesAsync(cancellationToken),
            $"Failed to get the properties of directory '{directoryPath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        var properties = response.Value;
        return new FileDirectoryDetails {
            ShareName = shareName,
            Path = string.Join("/", Split(directoryPath)),
            CreatedOn = properties.SmbProperties?.FileCreatedOn,
            LastModified = properties.LastModified,
            ETag = properties.ETag.ToString(),
            Metadata = new Dictionary<string, string>(properties.Metadata, StringComparer.OrdinalIgnoreCase)
        };
    }

    /// <inheritdoc/>
    public async Task SetDirectoryMetadataAsync(string shareName, string directoryPath, IDictionary<string, string> metadata, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(shareName, directoryPath);
        if (metadata == null) throw new ArgumentNullException(nameof(metadata));
        await StorageRequestExecutor.ExecuteAsync(
            () => directory.SetMetadataAsync(metadata, cancellationToken),
            $"Failed to set the metadata of directory '{directoryPath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task RenameDirectoryAsync(string shareName, string directoryPath, string newDirectoryPath, bool overwrite = false, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(shareName, directoryPath);
        Guard.SharePath(newDirectoryPath, nameof(newDirectoryPath));
        var options = new ShareFileRenameOptions { ReplaceIfExists = overwrite };
        await StorageRequestExecutor.ExecuteAsync(
            () => directory.RenameAsync(string.Join("/", Split(newDirectoryPath)), options, cancellationToken),
            $"Failed to rename directory '{directoryPath}' in share '{shareName}' to '{newDirectoryPath}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task RenameFileAsync(string shareName, string filePath, string newFilePath, bool overwrite = false, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        Guard.SharePath(newFilePath, nameof(newFilePath));
        var options = new ShareFileRenameOptions { ReplaceIfExists = overwrite, SourceConditions = LeaseConditions.For(leaseId) };
        await StorageRequestExecutor.ExecuteAsync(
            () => file.RenameAsync(string.Join("/", Split(newFilePath)), options, cancellationToken),
            $"Failed to rename file '{filePath}' in share '{shareName}' to '{newFilePath}'.", cancellationToken).ConfigureAwait(false);
    }
}
