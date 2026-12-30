namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <summary>
    /// The <see cref="GetBlobUri"/> operation returns the address of a blob, without calling Azure. This does
    /// not call Azure, does not check that the blob exists and does not grant access. To share a private blob,
    /// use <see cref="GenerateBlobSasUri"/>.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> with the address of the blob.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Uri GetBlobUri(string containerName, string blobName) {
        // The client may connect with a SAS token. The token is a secret, so it is not part of the address.
        var address = new BlobUriBuilder(GetBlob(containerName, blobName).Uri) { Sas = null, Query = string.Empty };
        return address.ToUri();
    }

    /// <summary>
    /// The <see cref="BlobExistsAsync"/> operation checks whether a blob exists in a container.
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
    /// A <see cref="bool"/> that is <c>true</c> if the blob exists; otherwise <c>false</c>.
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
    public async Task<bool> BlobExistsAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.ExistsAsync(cancellationToken),
            $"Failed to check whether blob '{blobName}' exists in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <summary>
    /// The <see cref="GetBlobDetailsAsync"/> operation returns the system properties and user-defined metadata
    /// of a blob, without its content.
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
    /// A <see cref="BlobDetails"/> for the blob.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if the blob does not exist or a failure occurs. It
    /// carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<BlobDetails> GetBlobDetailsAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.GetPropertiesAsync(cancellationToken: cancellationToken),
            $"Failed to get details of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return BlobDetailsMapper.ToBlobDetails(response.Value, containerName, blobName);
    }

    /// <summary>
    /// The <see cref="GetBlobsAsync"/> operation returns an async sequence of the blobs in a container, with
    /// their properties and metadata. Use <c>await foreach</c>. Errors are thrown while you read, not when you
    /// call.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="prefix">
    /// Optional. Only blobs whose names start with this text are listed.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the blobs with their properties and metadata, fetched from Azure
    /// page by page as you read them.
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
    public IAsyncEnumerable<BlobDetails> GetBlobsAsync(string containerName, string? prefix = null, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        return StorageRequestExecutor.StreamAsync(
            container.GetBlobsAsync(BlobTraits.Metadata, BlobStates.None, prefix, cancellationToken),
            blob => BlobDetailsMapper.ToBlobDetails(blob, containerName),
            $"Failed to list blobs in container '{containerName}'.",
            cancellationToken);
    }
}
