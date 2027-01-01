namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <inheritdoc/>
    public async Task<string> CreateShareSnapshotAsync(string shareName, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.CreateSnapshotAsync(cancellationToken: cancellationToken),
            $"Failed to snapshot file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.Snapshot;
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<string> GetShareSnapshotsAsync(string shareName, CancellationToken cancellationToken = default) {
        Guard.ResourceName(shareName, nameof(shareName));
        // Listing by prefix also returns other shares whose names start the same way.
        return StorageRequestExecutor.StreamAsync(
            _serviceClient.GetSharesAsync(ShareTraits.None, ShareStates.Snapshots, shareName, cancellationToken),
            share => share.Name == shareName ? share.Snapshot : null,
            $"Failed to list the snapshots of file share '{shareName}'.",
            cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteShareSnapshotAsync(string shareName, string snapshot, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        Guard.NotBlank(snapshot, nameof(snapshot));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.WithSnapshot(snapshot).DeleteIfExistsAsync(new ShareDeleteOptions(), cancellationToken),
            $"Failed to delete snapshot '{snapshot}' of file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public Task<Stream?> OpenReadFileSnapshotAsync(string shareName, string filePath, string snapshot, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        Guard.NotBlank(snapshot, nameof(snapshot));
        return OpenReadAsync(file.WithSnapshot(snapshot), $"file '{filePath}' in snapshot '{snapshot}' of share '{shareName}'", cancellationToken);
    }
}
