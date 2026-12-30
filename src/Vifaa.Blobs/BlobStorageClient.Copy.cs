namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <summary>
    /// The <see cref="CopyBlobAsync"/> operation copies a blob within the storage account. Azure copies in the
    /// background. This method returns only after the copy has finished.
    /// </summary>
    /// <param name="sourceContainerName">
    /// The container that holds the blob to copy.
    /// </param>
    /// <param name="sourceBlobName">
    /// The name of the blob to copy.
    /// </param>
    /// <param name="destinationContainerName">
    /// The container to write to. It has to exist.
    /// </param>
    /// <param name="destinationBlobName">
    /// The name to write. An existing blob with this name is replaced.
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
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task CopyBlobAsync(string sourceContainerName, string sourceBlobName, string destinationContainerName, string destinationBlobName, CancellationToken cancellationToken = default) {
        var source = GetBlob(sourceContainerName, sourceBlobName);
        var destination = GetBlob(destinationContainerName, destinationBlobName);
        await CopyAsync(source, destination, sourceConditions: null, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="MoveBlobAsync"/> operation moves a blob to another name or container. This is a copy
    /// followed by a delete. The source is deleted only after the copy succeeds, and only if it did not change
    /// in the meantime. If the delete fails, both blobs exist.
    /// A blob that has snapshots is not moved, because a copy does not carry them over.
    /// </summary>
    /// <param name="sourceContainerName">
    /// The container that holds the blob to move.
    /// </param>
    /// <param name="sourceBlobName">
    /// The name of the blob to move.
    /// </param>
    /// <param name="destinationContainerName">
    /// The container to write to. It has to exist.
    /// </param>
    /// <param name="destinationBlobName">
    /// The name to write. An existing blob with this name is replaced.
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
    /// A name or path is empty, white space or not one that Azure accepts. The destination is the same blob as the source.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task MoveBlobAsync(string sourceContainerName, string sourceBlobName, string destinationContainerName, string destinationBlobName, CancellationToken cancellationToken = default) {
        var source = GetBlob(sourceContainerName, sourceBlobName);
        var destination = GetBlob(destinationContainerName, destinationBlobName);
        if (source.Uri == destination.Uri)
            throw new ArgumentException("The destination is the same blob as the source.", nameof(destinationBlobName));

        var failure = $"Failed to move blob '{sourceBlobName}' from container '{sourceContainerName}'.";
        var properties = (await StorageRequestExecutor.ExecuteAsync(
            () => source.GetPropertiesAsync(cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false)).Value;

        // Azure would refuse the final delete, leaving two blobs, so refuse before copying anything.
        await foreach (var _ in GetBlobSnapshotsAsync(sourceContainerName, sourceBlobName, cancellationToken).ConfigureAwait(false))
            throw new AzureStorageException($"{failure} It has snapshots.", BlobErrorCode.SnapshotsPresent.ToString(), 409);

        // Both steps require the version that was read, so a change made during the move is never lost.
        var unchanged = new BlobRequestConditions { IfMatch = properties.ETag };
        await CopyAsync(source, destination, unchanged, cancellationToken).ConfigureAwait(false);
        await StorageRequestExecutor.ExecuteAsync(
            () => source.DeleteAsync(conditions: unchanged, cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="RenameBlobAsync"/> operation renames a blob within its container. It works like
    /// <see cref="MoveBlobAsync"/>: the blob is copied, then the original is deleted.
    /// A blob that has snapshots is not moved, because a copy does not carry them over.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="newBlobName">
    /// The new name of the blob.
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
    /// A name or path is empty, white space or not one that Azure accepts. The new name is the same as the current name.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task RenameBlobAsync(string containerName, string blobName, string newBlobName, CancellationToken cancellationToken = default) {
        if (blobName == newBlobName)
            throw new ArgumentException("The new name is the same as the current name.", nameof(newBlobName));
        return MoveBlobAsync(containerName, blobName, containerName, newBlobName, cancellationToken);
    }

    private static async Task CopyAsync(BlobClient source, BlobClient destination, BlobRequestConditions? sourceConditions, CancellationToken cancellationToken) {
        var failure = $"Failed to copy blob '{source.Name}' to '{destination.Name}'.";
        var options = new BlobCopyFromUriOptions { SourceConditions = sourceConditions };

        var copy = await StorageRequestExecutor.ExecuteAsync(
            () => destination.StartCopyFromUriAsync(source.Uri, options, cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        // Azure copies in the background. Wait for the result before reporting success.
        await StorageRequestExecutor.ExecuteAsync(async () => await copy.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false), failure, cancellationToken).ConfigureAwait(false);

        var result = (await StorageRequestExecutor.ExecuteAsync(
            () => destination.GetPropertiesAsync(cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false)).Value;
        if (result.BlobCopyStatus != CopyStatus.Success)
            throw new AzureStorageException($"{failure} {result.CopyStatusDescription}");
    }
}
