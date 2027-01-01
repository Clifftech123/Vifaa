namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <inheritdoc/>
    public async Task<bool> CreateAppendBlobAsync(string containerName, string blobName, string? contentType = null, bool overwrite = false, CancellationToken cancellationToken = default) {
        var blob = GetAppendBlob(containerName, blobName);
        var options = new AppendBlobCreateOptions {
            HttpHeaders = string.IsNullOrWhiteSpace(contentType) ? null : new BlobHttpHeaders { ContentType = contentType },
            Conditions = overwrite ? null : new AppendBlobRequestConditions { IfNoneMatch = ETag.All }
        };
        try {
            await StorageRequestExecutor.ExecuteAsync(
                () => blob.CreateAsync(options, cancellationToken),
                $"Failed to create append blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (AzureStorageException error) when (!overwrite && error.ErrorCode == BlobErrorCode.BlobAlreadyExists.ToString()) {
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<BlobAppendResult> AppendBlockAsync(string containerName, string blobName, Stream content, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetAppendBlob(containerName, blobName);
        if (content == null) throw new ArgumentNullException(nameof(content));
        var options = new AppendBlobAppendBlockOptions { Conditions = LeaseConditions.ForAppend(leaseId) };
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.AppendBlockAsync(content, options, cancellationToken),
            $"Failed to append to blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return new BlobAppendResult {
            Offset = long.Parse(response.Value.BlobAppendOffset, System.Globalization.CultureInfo.InvariantCulture),
            CommittedBlockCount = response.Value.BlobCommittedBlockCount,
            ETag = response.Value.ETag.ToString()
        };
    }

    /// <inheritdoc/>
    public async Task SealAppendBlobAsync(string containerName, string blobName, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetAppendBlob(containerName, blobName);
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.SealAsync(LeaseConditions.ForAppend(leaseId), cancellationToken),
            $"Failed to seal blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }
}
