namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <inheritdoc/>
    public IAsyncEnumerable<BlobDetails> GetBlobVersionsAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        Guard.BlobName(blobName, nameof(blobName));
        // The prefix also matches longer names, so keep only this blob's versions.
        return StorageRequestExecutor.StreamAsync(
            container.GetBlobsAsync(BlobTraits.Metadata, BlobStates.Version, blobName, cancellationToken),
            blob => blob.Name == blobName ? BlobDetailsMapper.ToBlobDetails(blob, containerName) : null,
            $"Failed to list versions of blob '{blobName}' in container '{containerName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Stream?> OpenReadBlobVersionAsync(string containerName, string blobName, string versionId, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        Guard.NotBlank(versionId, nameof(versionId));
        return OpenReadAsync(blob.WithVersion(versionId), $"Failed to read version '{versionId}' of blob '{blobName}' in container '{containerName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteBlobVersionAsync(string containerName, string blobName, string versionId, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        Guard.NotBlank(versionId, nameof(versionId));
        return DeleteIfExistsAsync(blob.WithVersion(versionId), $"Failed to delete version '{versionId}' of blob '{blobName}' in container '{containerName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task PromoteBlobVersionAsync(string containerName, string blobName, string versionId, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        Guard.NotBlank(versionId, nameof(versionId));
        return CopyAsync(blob.WithVersion(versionId), blob, sourceConditions: null, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Stream?> OpenReadBlobSnapshotAsync(string containerName, string blobName, string snapshot, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        Guard.NotBlank(snapshot, nameof(snapshot));
        return OpenReadAsync(blob.WithSnapshot(snapshot), $"Failed to read snapshot '{snapshot}' of blob '{blobName}' in container '{containerName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteBlobSnapshotAsync(string containerName, string blobName, string snapshot, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        Guard.NotBlank(snapshot, nameof(snapshot));
        return DeleteIfExistsAsync(blob.WithSnapshot(snapshot), $"Failed to delete snapshot '{snapshot}' of blob '{blobName}' in container '{containerName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task UndeleteBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.UndeleteAsync(cancellationToken),
            $"Failed to restore blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<BlobDetails> GetDeletedBlobsAsync(string containerName, string? prefix = null, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        return StorageRequestExecutor.StreamAsync(
            container.GetBlobsAsync(BlobTraits.Metadata, BlobStates.Deleted, prefix, cancellationToken),
            blob => blob.Deleted ? BlobDetailsMapper.ToBlobDetails(blob, containerName) : null,
            $"Failed to list deleted blobs in container '{containerName}'.", cancellationToken);
    }

    private static async Task<Stream?> OpenReadAsync(BlobClient blob, string failure, CancellationToken cancellationToken) {
        var response = await StorageRequestExecutor.ExecuteOrNullAsync(
            () => blob.DownloadStreamingAsync(cancellationToken: cancellationToken),
            BlobErrorCode.BlobNotFound.ToString(), failure, cancellationToken).ConfigureAwait(false);
        return response == null ? null : new StorageReadStream(response.Value.Content, failure);
    }

    private static async Task<bool> DeleteIfExistsAsync(BlobClient blob, string failure, CancellationToken cancellationToken) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.DeleteIfExistsAsync(cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        return response.Value;
    }
}
