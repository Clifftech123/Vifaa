namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <inheritdoc/>
    public async Task<string> StartCopyBlobFromUriAsync(Uri sourceUri, string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        RequireAbsolute(sourceUri);
        var copy = await StorageRequestExecutor.ExecuteAsync(
            () => blob.StartCopyFromUriAsync(sourceUri, cancellationToken: cancellationToken),
            $"Failed to start copying into blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return copy.Id;
    }

    /// <inheritdoc/>
    public async Task AbortBlobCopyAsync(string containerName, string blobName, string copyId, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        Guard.NotBlank(copyId, nameof(copyId));
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.AbortCopyFromUriAsync(copyId, cancellationToken: cancellationToken),
            $"Failed to abort the copy into blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task CopyBlobFromUriAsync(Uri sourceUri, string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        RequireAbsolute(sourceUri);
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.SyncCopyFromUriAsync(sourceUri, cancellationToken: cancellationToken),
            $"Failed to copy into blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    private static void RequireAbsolute(Uri sourceUri) {
        if (sourceUri == null) throw new ArgumentNullException(nameof(sourceUri));
        if (!sourceUri.IsAbsoluteUri) throw new ArgumentException("The source has to be an absolute address.", nameof(sourceUri));
    }
}
