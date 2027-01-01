namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <summary>
    /// The <see cref="GetSharesAsync"/> operation returns an async sequence of the names of the file shares in
    /// the storage account. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the share names.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    public IAsyncEnumerable<string> GetSharesAsync(CancellationToken cancellationToken = default) =>
        StorageRequestExecutor.StreamAsync(
            _serviceClient.GetSharesAsync(cancellationToken: cancellationToken),
            share => share.Name,
            "Failed to list file shares.",
            cancellationToken);

    /// <summary>
    /// The <see cref="CreateShareIfNotExistsAsync"/> operation creates a file share, if it does not already
    /// exist.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the share was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> CreateShareIfNotExistsAsync(string shareName, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.CreateIfNotExistsAsync(cancellationToken: cancellationToken),
            $"Failed to create file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response != null;
    }

    /// <summary>
    /// The <see cref="DeleteShareAsync"/> operation deletes a file share and everything in it, if the share
    /// exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="includeSnapshots">
    /// Optional. <c>true</c> to delete the snapshots of the share too. A share with snapshots cannot be deleted otherwise.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the share was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> DeleteShareAsync(string shareName, bool includeSnapshots = false, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.DeleteIfExistsAsync(new ShareDeleteOptions {
                ShareSnapshotsDeleteOption = includeSnapshots ? ShareSnapshotsDeleteOption.Include : null
            }, cancellationToken),
            $"Failed to delete file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <summary>
    /// The <see cref="ShareExistsAsync"/> operation checks whether a file share exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the share exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> ShareExistsAsync(string shareName, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.ExistsAsync(cancellationToken),
            $"Failed to check whether file share '{shareName}' exists.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <summary>
    /// The <see cref="SetShareQuotaAsync"/> operation sets the most data a file share can hold.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="quotaInGigabytes">
    /// The limit, from 1 to 102400 GiB.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="quotaInGigabytes"/> is not between 1 and 102400.
    /// </exception>
    public async Task SetShareQuotaAsync(string shareName, int quotaInGigabytes, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        if (quotaInGigabytes < 1 || quotaInGigabytes > 102400)
            throw new ArgumentOutOfRangeException(nameof(quotaInGigabytes), "Use a quota from 1 to 102400 GiB.");

        var options = new ShareSetPropertiesOptions { QuotaInGB = quotaInGigabytes };
        await StorageRequestExecutor.ExecuteAsync(
            () => share.SetPropertiesAsync(options, cancellationToken),
            $"Failed to set the quota of file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }
}
