namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <inheritdoc/>
    public async Task StageBlockAsync(string containerName, string blobName, string blockId, Stream content, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetBlockBlob(containerName, blobName);
        var encoded = BlockIds.Encode(blockId, nameof(blockId));
        if (content == null) throw new ArgumentNullException(nameof(content));
        var options = new BlockBlobStageBlockOptions { Conditions = LeaseConditions.ForBlob(leaseId) };
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.StageBlockAsync(encoded, content, options, cancellationToken),
            $"Failed to stage block '{blockId}' of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BlobUploadResult> CommitBlockListAsync(string containerName, string blobName, IEnumerable<string> blockIds, string? contentType = null, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetBlockBlob(containerName, blobName);
        if (blockIds == null) throw new ArgumentNullException(nameof(blockIds));
        var encoded = blockIds.Select(id => BlockIds.Encode(id, nameof(blockIds))).ToList();
        var options = new CommitBlockListOptions {
            Conditions = LeaseConditions.ForBlob(leaseId),
            HttpHeaders = string.IsNullOrWhiteSpace(contentType) ? null : new BlobHttpHeaders { ContentType = contentType }
        };
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.CommitBlockListAsync(encoded, options, cancellationToken),
            $"Failed to commit the blocks of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return new BlobUploadResult { ETag = response.Value.ETag.ToString(), LastModified = response.Value.LastModified };
    }

    /// <inheritdoc/>
    public async Task<BlobBlockList> GetBlockListAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlockBlob(containerName, blobName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.GetBlockListAsync(BlockListTypes.All, cancellationToken: cancellationToken),
            $"Failed to get the blocks of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return new BlobBlockList {
            CommittedBlocks = response.Value.CommittedBlocks.Select(ToBlockDetails).ToList(),
            UncommittedBlocks = response.Value.UncommittedBlocks.Select(ToBlockDetails).ToList()
        };
    }

    /// <inheritdoc/>
    public async Task<Stream> OpenWriteBlobAsync(string containerName, string blobName, string? contentType = null, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetBlockBlob(containerName, blobName);
        var options = new BlockBlobOpenWriteOptions {
            OpenConditions = LeaseConditions.ForBlob(leaseId),
            HttpHeaders = string.IsNullOrWhiteSpace(contentType) ? null : new BlobHttpHeaders { ContentType = contentType }
        };
        // The SDK can only open a block blob for writing by replacing it.
        return await StorageRequestExecutor.ExecuteAsync(
            () => blob.OpenWriteAsync(overwrite: true, options, cancellationToken),
            $"Failed to open blob '{blobName}' in container '{containerName}' for writing.", cancellationToken).ConfigureAwait(false);
    }

    private static BlobBlockDetails ToBlockDetails(BlobBlock block) =>
        new BlobBlockDetails { Id = BlockIds.Decode(block.Name), Size = block.SizeLong };
}
