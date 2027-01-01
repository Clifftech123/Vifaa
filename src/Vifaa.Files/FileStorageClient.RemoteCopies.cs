namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <inheritdoc/>
    public async Task<string> StartCopyFileFromUriAsync(string shareName, string filePath, Uri sourceUri, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        if (sourceUri == null) throw new ArgumentNullException(nameof(sourceUri));
        if (!sourceUri.IsAbsoluteUri) throw new ArgumentException("Give the full address of the source.", nameof(sourceUri));
        await CreateParentDirectoriesAsync(shareName, filePath, cancellationToken).ConfigureAwait(false);
        var options = new ShareFileCopyOptions { Conditions = LeaseConditions.For(leaseId) };
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => file.StartCopyAsync(sourceUri, options, cancellationToken),
            $"Failed to start copying into file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.CopyId;
    }

    /// <inheritdoc/>
    public async Task AbortFileCopyAsync(string shareName, string filePath, string copyId, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        Guard.NotBlank(copyId, nameof(copyId));
        await StorageRequestExecutor.ExecuteAsync(
            () => file.AbortCopyAsync(copyId, LeaseConditions.For(leaseId), cancellationToken),
            $"Failed to stop copy '{copyId}' into file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }
}
