namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <summary>
    /// The <see cref="CreateBlobSnapshotAsync"/> operation creates a read-only snapshot of a blob as it is now.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the identifier of the snapshot.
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
    public async Task<string> CreateBlobSnapshotAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.CreateSnapshotAsync(cancellationToken: cancellationToken),
            $"Failed to create a snapshot of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.Snapshot;
    }

    /// <summary>
    /// The <see cref="GetBlobSnapshotsAsync"/> operation returns an async sequence of the snapshot identifiers
    /// of a blob. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the snapshot identifiers, fetched from Azure page by page as you
    /// read them.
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
    public IAsyncEnumerable<string> GetBlobSnapshotsAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        Guard.BlobName(blobName, nameof(blobName));

        // The prefix also matches longer names, so keep only this blob's snapshots.
        return StorageRequestExecutor.StreamAsync(
            container.GetBlobsAsync(BlobTraits.None, BlobStates.Snapshots, blobName, cancellationToken),
            blob => blob.Name == blobName ? blob.Snapshot : null,
            $"Failed to list snapshots of blob '{blobName}' in container '{containerName}'.",
            cancellationToken);
    }
}
