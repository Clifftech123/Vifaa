namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/lease-blob
    private static readonly TimeSpan s_minLease = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan s_maxLease = TimeSpan.FromSeconds(60);

    /// <inheritdoc/>
    public Task<string> AcquireBlobLeaseAsync(string containerName, string blobName, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default) =>
        AcquireAsync(GetBlob(containerName, blobName).GetBlobLeaseClient(proposedLeaseId), leaseDuration,
            $"Failed to lease blob '{blobName}' in container '{containerName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task RenewBlobLeaseAsync(string containerName, string blobName, string leaseId, CancellationToken cancellationToken = default) =>
        RenewAsync(GetBlob(containerName, blobName).GetBlobLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to renew the lease of blob '{blobName}' in container '{containerName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ChangeBlobLeaseAsync(string containerName, string blobName, string leaseId, string newLeaseId, CancellationToken cancellationToken = default) =>
        ChangeAsync(GetBlob(containerName, blobName).GetBlobLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))), RequireLeaseId(newLeaseId, nameof(newLeaseId)),
            $"Failed to change the lease of blob '{blobName}' in container '{containerName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ReleaseBlobLeaseAsync(string containerName, string blobName, string leaseId, CancellationToken cancellationToken = default) =>
        ReleaseAsync(GetBlob(containerName, blobName).GetBlobLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to release the lease of blob '{blobName}' in container '{containerName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task<TimeSpan> BreakBlobLeaseAsync(string containerName, string blobName, TimeSpan? breakPeriod = null, CancellationToken cancellationToken = default) =>
        BreakAsync(GetBlob(containerName, blobName).GetBlobLeaseClient(), breakPeriod,
            $"Failed to break the lease of blob '{blobName}' in container '{containerName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task<string> AcquireContainerLeaseAsync(string containerName, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default) =>
        AcquireAsync(GetContainer(containerName).GetBlobLeaseClient(proposedLeaseId), leaseDuration,
            $"Failed to lease container '{containerName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task RenewContainerLeaseAsync(string containerName, string leaseId, CancellationToken cancellationToken = default) =>
        RenewAsync(GetContainer(containerName).GetBlobLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to renew the lease of container '{containerName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ChangeContainerLeaseAsync(string containerName, string leaseId, string newLeaseId, CancellationToken cancellationToken = default) =>
        ChangeAsync(GetContainer(containerName).GetBlobLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))), RequireLeaseId(newLeaseId, nameof(newLeaseId)),
            $"Failed to change the lease of container '{containerName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ReleaseContainerLeaseAsync(string containerName, string leaseId, CancellationToken cancellationToken = default) =>
        ReleaseAsync(GetContainer(containerName).GetBlobLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to release the lease of container '{containerName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task<TimeSpan> BreakContainerLeaseAsync(string containerName, TimeSpan? breakPeriod = null, CancellationToken cancellationToken = default) =>
        BreakAsync(GetContainer(containerName).GetBlobLeaseClient(), breakPeriod,
            $"Failed to break the lease of container '{containerName}'.", cancellationToken);

    private static async Task<string> AcquireAsync(BlobLeaseClient lease, TimeSpan? leaseDuration, string failure, CancellationToken cancellationToken) {
        if (leaseDuration is { } duration && (duration < s_minLease || duration > s_maxLease))
            throw new ArgumentOutOfRangeException(nameof(leaseDuration), duration, "Use 15 to 60 seconds, or null for a lease that lasts until it is released.");
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => lease.AcquireAsync(leaseDuration ?? BlobLeaseClient.InfiniteLeaseDuration, cancellationToken: cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        return response.Value.LeaseId;
    }

    private static Task RenewAsync(BlobLeaseClient lease, string failure, CancellationToken cancellationToken) =>
        StorageRequestExecutor.ExecuteAsync(() => lease.RenewAsync(cancellationToken: cancellationToken), failure, cancellationToken);

    private static Task ChangeAsync(BlobLeaseClient lease, string newLeaseId, string failure, CancellationToken cancellationToken) =>
        StorageRequestExecutor.ExecuteAsync(() => lease.ChangeAsync(newLeaseId, cancellationToken: cancellationToken), failure, cancellationToken);

    private static Task ReleaseAsync(BlobLeaseClient lease, string failure, CancellationToken cancellationToken) =>
        StorageRequestExecutor.ExecuteAsync(() => lease.ReleaseAsync(cancellationToken: cancellationToken), failure, cancellationToken);

    private static async Task<TimeSpan> BreakAsync(BlobLeaseClient lease, TimeSpan? breakPeriod, string failure, CancellationToken cancellationToken) {
        if (breakPeriod is { } period && (period < TimeSpan.Zero || period > s_maxLease))
            throw new ArgumentOutOfRangeException(nameof(breakPeriod), period, "Use 0 to 60 seconds.");
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => lease.BreakAsync(breakPeriod, cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        return TimeSpan.FromSeconds(response.Value.LeaseTime.GetValueOrDefault());
    }

    private static string RequireLeaseId(string leaseId, string paramName) {
        Guard.NotBlank(leaseId, paramName);
        return leaseId;
    }
}
