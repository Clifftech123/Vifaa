using Azure.Storage.Files.Shares.Specialized;

namespace Vifaa.Files;

public partial class FileStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/lease-share
    private static readonly TimeSpan s_minLease = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan s_maxLease = TimeSpan.FromSeconds(60);

    /// <inheritdoc/>
    public async Task<string> AcquireFileLeaseAsync(string shareName, string filePath, string? proposedLeaseId = null, CancellationToken cancellationToken = default) {
        var lease = GetFile(shareName, filePath).GetShareLeaseClient(proposedLeaseId);
        // A file lease has no duration: it lasts until it is released or broken.
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => lease.AcquireAsync(cancellationToken),
            $"Failed to lease file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.LeaseId;
    }

    /// <inheritdoc/>
    public Task ChangeFileLeaseAsync(string shareName, string filePath, string leaseId, string newLeaseId, CancellationToken cancellationToken = default) =>
        ChangeAsync(GetFile(shareName, filePath).GetShareLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))), RequireLeaseId(newLeaseId, nameof(newLeaseId)),
            $"Failed to change the lease of file '{filePath}' in share '{shareName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ReleaseFileLeaseAsync(string shareName, string filePath, string leaseId, CancellationToken cancellationToken = default) =>
        ReleaseAsync(GetFile(shareName, filePath).GetShareLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to release the lease of file '{filePath}' in share '{shareName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task BreakFileLeaseAsync(string shareName, string filePath, CancellationToken cancellationToken = default) =>
        BreakAsync(GetFile(shareName, filePath).GetShareLeaseClient(),
            $"Failed to break the lease of file '{filePath}' in share '{shareName}'.", cancellationToken);

    /// <inheritdoc/>
    public async Task<string> AcquireShareLeaseAsync(string shareName, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default) {
        var lease = GetShare(shareName).GetShareLeaseClient(proposedLeaseId);
        if (leaseDuration is { } duration && (duration < s_minLease || duration > s_maxLease))
            throw new ArgumentOutOfRangeException(nameof(leaseDuration), duration, "Use 15 to 60 seconds, or null for a lease that lasts until it is released.");
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => lease.AcquireAsync(leaseDuration ?? ShareLeaseClient.InfiniteLeaseDuration, cancellationToken),
            $"Failed to lease file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.LeaseId;
    }

    /// <inheritdoc/>
    public async Task RenewShareLeaseAsync(string shareName, string leaseId, CancellationToken cancellationToken = default) {
        var lease = GetShare(shareName).GetShareLeaseClient(RequireLeaseId(leaseId, nameof(leaseId)));
        await StorageRequestExecutor.ExecuteAsync(
            () => lease.RenewAsync(cancellationToken),
            $"Failed to renew the lease of file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task ChangeShareLeaseAsync(string shareName, string leaseId, string newLeaseId, CancellationToken cancellationToken = default) =>
        ChangeAsync(GetShare(shareName).GetShareLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))), RequireLeaseId(newLeaseId, nameof(newLeaseId)),
            $"Failed to change the lease of file share '{shareName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ReleaseShareLeaseAsync(string shareName, string leaseId, CancellationToken cancellationToken = default) =>
        ReleaseAsync(GetShare(shareName).GetShareLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to release the lease of file share '{shareName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task BreakShareLeaseAsync(string shareName, CancellationToken cancellationToken = default) =>
        BreakAsync(GetShare(shareName).GetShareLeaseClient(),
            $"Failed to break the lease of file share '{shareName}'.", cancellationToken);

    private static Task ChangeAsync(ShareLeaseClient lease, string newLeaseId, string failure, CancellationToken cancellationToken) =>
        StorageRequestExecutor.ExecuteAsync(() => lease.ChangeAsync(newLeaseId, cancellationToken), failure, cancellationToken);

    private static Task ReleaseAsync(ShareLeaseClient lease, string failure, CancellationToken cancellationToken) =>
        StorageRequestExecutor.ExecuteAsync(() => lease.ReleaseAsync(cancellationToken), failure, cancellationToken);

    private static Task BreakAsync(ShareLeaseClient lease, string failure, CancellationToken cancellationToken) =>
        StorageRequestExecutor.ExecuteAsync(() => lease.BreakAsync(cancellationToken), failure, cancellationToken);

    private static string RequireLeaseId(string leaseId, string paramName) {
        Guard.NotBlank(leaseId, paramName);
        return leaseId;
    }
}
