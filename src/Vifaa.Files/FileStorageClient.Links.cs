namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <inheritdoc/>
    public async Task CreateHardLinkAsync(string shareName, string linkPath, string targetFilePath, CancellationToken cancellationToken = default) {
        var link = GetFile(shareName, linkPath);
        Guard.SharePath(targetFilePath, nameof(targetFilePath));
        await StorageRequestExecutor.ExecuteAsync(
            () => link.CreateHardLinkAsync(string.Join("/", Split(targetFilePath)), conditions: null, cancellationToken),
            $"Failed to link '{linkPath}' to file '{targetFilePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task CreateSymbolicLinkAsync(string shareName, string linkPath, string target, CancellationToken cancellationToken = default) {
        var link = GetFile(shareName, linkPath);
        Guard.NotBlank(target, nameof(target));
        await StorageRequestExecutor.ExecuteAsync(
            () => link.CreateSymbolicLinkAsync(target, new ShareFileCreateSymbolicLinkOptions(), cancellationToken),
            $"Failed to create symbolic link '{linkPath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<string> GetSymbolicLinkTargetAsync(string shareName, string linkPath, CancellationToken cancellationToken = default) {
        var link = GetFile(shareName, linkPath);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => link.GetSymbolicLinkAsync(cancellationToken),
            $"Failed to read symbolic link '{linkPath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.LinkText;
    }
}
