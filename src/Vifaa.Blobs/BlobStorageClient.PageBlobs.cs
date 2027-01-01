namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <inheritdoc/>
    public async Task<bool> CreatePageBlobAsync(string containerName, string blobName, long size, bool overwrite = false, CancellationToken cancellationToken = default) {
        var blob = GetPageBlob(containerName, blobName);
        PageAlignment.Require(size, nameof(size));
        var options = new PageBlobCreateOptions { Conditions = overwrite ? null : new PageBlobRequestConditions { IfNoneMatch = ETag.All } };
        try {
            await StorageRequestExecutor.ExecuteAsync(
                () => blob.CreateAsync(size, options, cancellationToken),
                $"Failed to create page blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (AzureStorageException error) when (!overwrite && error.ErrorCode == BlobErrorCode.BlobAlreadyExists.ToString()) {
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task UploadPagesAsync(string containerName, string blobName, long offset, Stream content, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetPageBlob(containerName, blobName);
        PageAlignment.Require(offset, nameof(offset));
        if (content == null) throw new ArgumentNullException(nameof(content));
        var options = new PageBlobUploadPagesOptions { Conditions = LeaseConditions.ForPages(leaseId) };
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.UploadPagesAsync(content, offset, options, cancellationToken),
            $"Failed to write pages of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task ClearPagesAsync(string containerName, string blobName, long offset, long length, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetPageBlob(containerName, blobName);
        PageAlignment.Require(offset, nameof(offset));
        PageAlignment.Require(length, nameof(length));
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.ClearPagesAsync(new HttpRange(offset, length), LeaseConditions.ForPages(leaseId), cancellationToken),
            $"Failed to clear pages of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<BlobPageRange>> GetPageRangesAsync(string containerName, string blobName, string? previousSnapshot = null, CancellationToken cancellationToken = default) {
        var blob = GetPageBlob(containerName, blobName);
        var failure = $"Failed to get the page ranges of blob '{blobName}' in container '{containerName}'.";
        var source = previousSnapshot == null
            ? blob.GetAllPageRangesAsync(cancellationToken: cancellationToken)
            : blob.GetAllPageRangesDiffAsync(new GetPageRangesDiffOptions { PreviousSnapshot = previousSnapshot }, cancellationToken);
        var ranges = new List<BlobPageRange>();
        await foreach (var range in StorageRequestExecutor.StreamAsync(source,
            static item => new BlobPageRange { Offset = item.Range.Offset, Length = item.Range.Length.GetValueOrDefault(), IsCleared = item.IsClear },
            failure, cancellationToken).ConfigureAwait(false))
            ranges.Add(range);
        return ranges;
    }

    /// <inheritdoc/>
    public async Task ResizePageBlobAsync(string containerName, string blobName, long size, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetPageBlob(containerName, blobName);
        PageAlignment.Require(size, nameof(size));
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.ResizeAsync(size, LeaseConditions.ForPages(leaseId), cancellationToken),
            $"Failed to resize blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }
}
