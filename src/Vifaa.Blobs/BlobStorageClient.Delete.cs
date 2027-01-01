namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <summary>
    /// The <see cref="DeleteBlobAsync"/> operation deletes a blob, if it exists. A blob that has snapshots
    /// cannot be deleted until the snapshots are removed.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="includeSnapshots">
    /// Whether to delete the snapshots of the blob along with it. The default is <c>false</c>, and Azure then
    /// refuses to delete a blob that has snapshots.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the blob was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> DeleteBlobAsync(string containerName, string blobName, bool includeSnapshots = false, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.DeleteIfExistsAsync(
                includeSnapshots ? DeleteSnapshotsOption.IncludeSnapshots : DeleteSnapshotsOption.None,
                LeaseConditions.ForBlob(leaseId), cancellationToken),
            $"Failed to delete blob '{blobName}' from container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <summary>
    /// The <see cref="DeleteBlobsAsync"/> operation deletes several blobs, one at a time. The work stops at the
    /// first failure, and the exception lists what was already deleted.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobNames">
    /// The names of the blobs to delete.
    /// </param>
    /// <param name="includeSnapshots">
    /// Whether to delete the snapshots of the blob along with it. The default is <c>false</c>, and Azure then
    /// refuses to delete a blob that has snapshots.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the names of the blobs that were deleted. Names that did not exist are left out.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<IReadOnlyList<string>> DeleteBlobsAsync(string containerName, IEnumerable<string> blobNames, bool includeSnapshots = false, CancellationToken cancellationToken = default) {
        _ = GetContainer(containerName);
        if (blobNames == null) throw new ArgumentNullException(nameof(blobNames));
        // Check every name before deleting, so bad input does not leave a batch half done.
        var names = blobNames.ToList();
        foreach (var name in names) Guard.BlobName(name, nameof(blobNames));

        var deleted = new List<string>();
        try {
            foreach (var blobName in names) {
                if (await DeleteBlobAsync(containerName, blobName, includeSnapshots, cancellationToken: cancellationToken).ConfigureAwait(false))
                    deleted.Add(blobName);
            }
            return deleted;
        }
        catch (AzureStorageException error) {
            throw new AzureStorageException(
                $"Deleted {deleted.Count} blobs from container '{containerName}' before a failure. Deleted: {string.Join(", ", deleted)}",
                error.ErrorCode, error.StatusCode, error);
        }
    }
}
