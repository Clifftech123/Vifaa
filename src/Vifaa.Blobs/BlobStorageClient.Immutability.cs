namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <inheritdoc/>
    public async Task SetBlobLegalHoldAsync(string containerName, string blobName, bool hasLegalHold, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.SetLegalHoldAsync(hasLegalHold, cancellationToken),
            $"Failed to set the legal hold of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task SetBlobImmutabilityPolicyAsync(string containerName, string blobName, DateTimeOffset expiresOn, BlobImmutabilityPolicyMode mode = BlobImmutabilityPolicyMode.Unlocked, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        if (mode == BlobImmutabilityPolicyMode.Mutable)
            throw new ArgumentException("Use Unlocked or Locked. To remove a policy, use DeleteBlobImmutabilityPolicyAsync.", nameof(mode));
        var policy = new BlobImmutabilityPolicy { ExpiresOn = expiresOn, PolicyMode = mode };
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.SetImmutabilityPolicyAsync(policy, cancellationToken: cancellationToken),
            $"Failed to set the immutability policy of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task DeleteBlobImmutabilityPolicyAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.DeleteImmutabilityPolicyAsync(cancellationToken),
            $"Failed to delete the immutability policy of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }
}
