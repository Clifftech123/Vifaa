namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/datalakestoragegen2/path/lease
    private static readonly TimeSpan s_minLease = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan s_maxLease = TimeSpan.FromSeconds(60);

    /// <inheritdoc/>
    public Task<string> AcquirePathLeaseAsync(string fileSystemName, string path, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default) =>
        AcquireAsync(GetPath(fileSystemName, path).GetDataLakeLeaseClient(proposedLeaseId), leaseDuration,
            $"Failed to lease '{path}' in file system '{fileSystemName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task RenewPathLeaseAsync(string fileSystemName, string path, string leaseId, CancellationToken cancellationToken = default) =>
        RenewAsync(GetPath(fileSystemName, path).GetDataLakeLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to renew the lease of '{path}' in file system '{fileSystemName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ChangePathLeaseAsync(string fileSystemName, string path, string leaseId, string newLeaseId, CancellationToken cancellationToken = default) =>
        ChangeAsync(GetPath(fileSystemName, path).GetDataLakeLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))), RequireLeaseId(newLeaseId, nameof(newLeaseId)),
            $"Failed to change the lease of '{path}' in file system '{fileSystemName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ReleasePathLeaseAsync(string fileSystemName, string path, string leaseId, CancellationToken cancellationToken = default) =>
        ReleaseAsync(GetPath(fileSystemName, path).GetDataLakeLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to release the lease of '{path}' in file system '{fileSystemName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task<TimeSpan> BreakPathLeaseAsync(string fileSystemName, string path, TimeSpan? breakPeriod = null, CancellationToken cancellationToken = default) =>
        BreakAsync(GetPath(fileSystemName, path).GetDataLakeLeaseClient(), breakPeriod,
            $"Failed to break the lease of '{path}' in file system '{fileSystemName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task<string> AcquireFileSystemLeaseAsync(string fileSystemName, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default) =>
        AcquireAsync(GetFileSystem(fileSystemName).GetDataLakeLeaseClient(proposedLeaseId), leaseDuration,
            $"Failed to lease file system '{fileSystemName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task RenewFileSystemLeaseAsync(string fileSystemName, string leaseId, CancellationToken cancellationToken = default) =>
        RenewAsync(GetFileSystem(fileSystemName).GetDataLakeLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to renew the lease of file system '{fileSystemName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ChangeFileSystemLeaseAsync(string fileSystemName, string leaseId, string newLeaseId, CancellationToken cancellationToken = default) =>
        ChangeAsync(GetFileSystem(fileSystemName).GetDataLakeLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))), RequireLeaseId(newLeaseId, nameof(newLeaseId)),
            $"Failed to change the lease of file system '{fileSystemName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task ReleaseFileSystemLeaseAsync(string fileSystemName, string leaseId, CancellationToken cancellationToken = default) =>
        ReleaseAsync(GetFileSystem(fileSystemName).GetDataLakeLeaseClient(RequireLeaseId(leaseId, nameof(leaseId))),
            $"Failed to release the lease of file system '{fileSystemName}'.", cancellationToken);

    /// <inheritdoc/>
    public Task<TimeSpan> BreakFileSystemLeaseAsync(string fileSystemName, TimeSpan? breakPeriod = null, CancellationToken cancellationToken = default) =>
        BreakAsync(GetFileSystem(fileSystemName).GetDataLakeLeaseClient(), breakPeriod,
            $"Failed to break the lease of file system '{fileSystemName}'.", cancellationToken);

    private static async Task<string> AcquireAsync(DataLakeLeaseClient lease, TimeSpan? leaseDuration, string failure, CancellationToken cancellationToken) {
        if (leaseDuration is { } duration && (duration < s_minLease || duration > s_maxLease))
            throw new ArgumentOutOfRangeException(nameof(leaseDuration), duration, "Use 15 to 60 seconds, or null for a lease that lasts until it is released.");
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => lease.AcquireAsync(leaseDuration ?? DataLakeLeaseClient.InfiniteLeaseDuration, cancellationToken: cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        return response.Value.LeaseId;
    }

    private static Task RenewAsync(DataLakeLeaseClient lease, string failure, CancellationToken cancellationToken) =>
        StorageRequestExecutor.ExecuteAsync(() => lease.RenewAsync(cancellationToken: cancellationToken), failure, cancellationToken);

    private static Task ChangeAsync(DataLakeLeaseClient lease, string newLeaseId, string failure, CancellationToken cancellationToken) =>
        StorageRequestExecutor.ExecuteAsync(() => lease.ChangeAsync(newLeaseId, cancellationToken: cancellationToken), failure, cancellationToken);

    private static Task ReleaseAsync(DataLakeLeaseClient lease, string failure, CancellationToken cancellationToken) =>
        StorageRequestExecutor.ExecuteAsync(() => lease.ReleaseAsync(cancellationToken: cancellationToken), failure, cancellationToken);

    private static async Task<TimeSpan> BreakAsync(DataLakeLeaseClient lease, TimeSpan? breakPeriod, string failure, CancellationToken cancellationToken) {
        if (breakPeriod is { } period && (period < TimeSpan.Zero || period > s_maxLease))
            throw new ArgumentOutOfRangeException(nameof(breakPeriod), period, "Use 0 to 60 seconds.");
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => lease.BreakAsync(breakPeriod, cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        return TimeSpan.FromSeconds(response.Value.LeaseTime ?? 0);
    }

    private static string RequireLeaseId(string leaseId, string paramName) {
        Guard.NotBlank(leaseId, paramName);
        return leaseId;
    }
}
