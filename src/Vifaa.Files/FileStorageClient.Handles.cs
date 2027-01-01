namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <inheritdoc/>
    public IAsyncEnumerable<FileHandle> GetDirectoryHandlesAsync(string shareName, string? directoryPath = null, bool recursive = false, CancellationToken cancellationToken = default) {
        var directory = GetDirectoryOrRoot(shareName, directoryPath);
        return StorageRequestExecutor.StreamAsync(
            directory.GetHandlesAsync(recursive, cancellationToken), ToFileHandle,
            $"Failed to list the open handles in share '{shareName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<FileHandle> GetFileHandlesAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        return StorageRequestExecutor.StreamAsync(
            file.GetHandlesAsync(cancellationToken), ToFileHandle,
            $"Failed to list the open handles of file '{filePath}' in share '{shareName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<FileCloseHandlesResult> CloseDirectoryHandlesAsync(string shareName, string? directoryPath = null, bool recursive = false, CancellationToken cancellationToken = default) {
        var directory = GetDirectoryOrRoot(shareName, directoryPath);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => directory.ForceCloseAllHandlesAsync(recursive, cancellationToken),
            $"Failed to close the open handles in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return ToResult(response);
    }

    /// <inheritdoc/>
    public async Task<FileCloseHandlesResult> CloseFileHandlesAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => file.ForceCloseAllHandlesAsync(cancellationToken),
            $"Failed to close the open handles of file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return ToResult(response);
    }

    /// <inheritdoc/>
    public async Task<FileCloseHandlesResult> CloseHandleAsync(string shareName, string handleId, CancellationToken cancellationToken = default) {
        var root = GetShare(shareName).GetRootDirectoryClient();
        Guard.NotBlank(handleId, nameof(handleId));
        // "*" would close every handle, which CloseDirectoryHandlesAsync does on purpose.
        if (handleId == "*") throw new ArgumentException("Give the id of one handle. To close all of them, use CloseDirectoryHandlesAsync.", nameof(handleId));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => root.ForceCloseHandleAsync(handleId, cancellationToken),
            $"Failed to close handle '{handleId}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return new FileCloseHandlesResult { ClosedCount = response.Value.ClosedHandlesCount, FailedCount = response.Value.FailedHandlesCount };
    }

    private ShareDirectoryClient GetDirectoryOrRoot(string shareName, string? directoryPath) =>
        string.IsNullOrEmpty(directoryPath) ? GetShare(shareName).GetRootDirectoryClient() : GetDirectory(shareName, directoryPath!);

    private static FileHandle ToFileHandle(ShareFileHandle handle) => new() {
        HandleId = handle.HandleId,
        Path = handle.Path,
        ClientIp = handle.ClientIp,
        ClientName = handle.ClientName,
        SessionId = handle.SessionId,
        OpenedOn = handle.OpenedOn ?? default,
        LastReconnectedOn = handle.LastReconnectedOn
    };

    private static FileCloseHandlesResult ToResult(CloseHandlesResult result) =>
        new() { ClosedCount = result.ClosedHandlesCount, FailedCount = result.FailedHandlesCount };
}
