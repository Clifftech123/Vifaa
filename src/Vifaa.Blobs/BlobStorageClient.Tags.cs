namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    // https://learn.microsoft.com/azure/storage/blobs/storage-manage-find-blobs#setting-blob-index-tags
    private const int MaxTags = 10;

    /// <inheritdoc/>
    public async Task<IDictionary<string, string>> GetBlobTagsAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.GetTagsAsync(cancellationToken: cancellationToken),
            $"Failed to get the tags of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, string>(response.Value.Tags, StringComparer.Ordinal);
    }

    /// <inheritdoc/>
    public async Task SetBlobTagsAsync(string containerName, string blobName, IDictionary<string, string> tags, string? leaseId = null, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        if (tags == null) throw new ArgumentNullException(nameof(tags));
        if (tags.Count > MaxTags) throw new ArgumentException($"A blob has at most {MaxTags} tags.", nameof(tags));
        await StorageRequestExecutor.ExecuteAsync(
            () => blob.SetTagsAsync(tags, LeaseConditions.ForBlob(leaseId), cancellationToken),
            $"Failed to set the tags of blob '{blobName}' in container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<BlobTagMatch> FindBlobsByTagsAsync(string tagFilter, string? containerName = null, CancellationToken cancellationToken = default) {
        Guard.NotBlank(tagFilter, nameof(tagFilter));
        var source = containerName == null
            ? _serviceClient.FindBlobsByTagsAsync(tagFilter, cancellationToken)
            : GetContainer(containerName).FindBlobsByTagsAsync(tagFilter, cancellationToken);
        return StorageRequestExecutor.StreamAsync(source,
            static item => new BlobTagMatch {
                ContainerName = item.BlobContainerName,
                Name = item.BlobName,
                Tags = new Dictionary<string, string>(item.Tags ?? new Dictionary<string, string>(), StringComparer.Ordinal)
            },
            "Failed to find blobs by tags.", cancellationToken);
    }
}
