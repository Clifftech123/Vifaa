namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <summary>
    /// The <see cref="GetBlobMetadataAsync"/> operation returns the user-defined metadata of a blob.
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
    /// A dictionary of the name and value pairs. Keys ignore case.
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
    public async Task<IDictionary<string, string>> GetBlobMetadataAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.GetPropertiesAsync(cancellationToken: cancellationToken),
            $"Failed to get metadata of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.Metadata.ToCaseInsensitiveDictionary();
    }

    /// <summary>
    /// The <see cref="SetBlobMetadataAsync"/> operation sets user-defined metadata on a blob, replacing all the
    /// metadata it already has.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="metadata">
    /// The name and value pairs to store. They replace all existing metadata.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry it.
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
    public async Task SetBlobMetadataAsync(string containerName, string blobName, IDictionary<string, string> metadata, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        if (metadata == null) throw new ArgumentNullException(nameof(metadata));
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.SetMetadataAsync(metadata, LeaseConditions.ForBlob(leaseId), cancellationToken),
            $"Failed to set metadata on blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="SetBlobContentTypeAsync"/> operation changes the content type of a blob. The other HTTP
    /// headers and the content hash are kept. The call fails if the blob changes while it runs.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="contentType">
    /// The new MIME type, such as <c>application/pdf</c>.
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
    public async Task SetBlobContentTypeAsync(string containerName, string blobName, string contentType, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        Guard.NotBlank(contentType, nameof(contentType));
        var failure = $"Failed to set the content type of blob '{blobName}' in container '{containerName}'.";

        var properties = (await StorageRequestExecutor.ExecuteAsync(
            () => blob.GetPropertiesAsync(cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false)).Value;

        // Azure replaces every HTTP header at once, so the other headers have to be sent back unchanged.
        var headers = new BlobHttpHeaders {
            ContentType = contentType,
            ContentHash = properties.ContentHash,
            ContentEncoding = properties.ContentEncoding,
            ContentLanguage = properties.ContentLanguage,
            ContentDisposition = properties.ContentDisposition,
            CacheControl = properties.CacheControl
        };
        var unchanged = new BlobRequestConditions { IfMatch = properties.ETag };
        await StorageRequestExecutor.ExecuteAsync(() => blob.SetHttpHeadersAsync(headers, unchanged, cancellationToken), failure, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="SetBlobAccessTierAsync"/> operation moves a blob to another access tier. An archived blob
    /// has to be moved back to a warmer tier before it can be read, which can take hours.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="accessTier">
    /// The tier to move the blob to.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="accessTier"/> is not a known tier.
    /// </exception>
    public async Task SetBlobAccessTierAsync(string containerName, string blobName, BlobAccessTier accessTier, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var tier = accessTier.ToAccessTier();
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.SetAccessTierAsync(tier, cancellationToken: cancellationToken),
            $"Failed to set the access tier of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task SetBlobHttpHeadersAsync(string containerName, string blobName, BlobHttpHeaders headers, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        if (headers == null) throw new ArgumentNullException(nameof(headers));
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.SetHttpHeadersAsync(headers, LeaseConditions.ForBlob(leaseId), cancellationToken),
            $"Failed to set the HTTP headers of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }
}
