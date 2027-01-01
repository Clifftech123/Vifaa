namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    // https://learn.microsoft.com/azure/storage/blobs/storage-manage-find-blobs
    private const int MaxTags = 10;

    /// <inheritdoc/>
    public async Task<DataLakeDirectoryDetails> GetDirectoryDetailsAsync(string fileSystemName, string directoryPath, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(fileSystemName, directoryPath, nameof(directoryPath));
        var failure = $"Failed to get the properties of directory '{directoryPath}' in file system '{fileSystemName}'.";
        var properties = await GetPropertiesOrNullAsync(directory, failure, cancellationToken).ConfigureAwait(false);
        if (properties == null || !properties.IsDirectory)
            throw new AzureStorageException($"{failure} There is no such directory.", PathNotFound, 404);
        return new DataLakeDirectoryDetails {
            FileSystemName = fileSystemName,
            Path = directoryPath,
            Owner = properties.Owner,
            Group = properties.Group,
            Permissions = properties.Permissions,
            CreatedOn = properties.CreatedOn,
            LastModified = properties.LastModified,
            ETag = properties.ETag.ToString(),
            Metadata = new Dictionary<string, string>(properties.Metadata, StringComparer.OrdinalIgnoreCase)
        };
    }

    /// <inheritdoc/>
    public async Task SetPathMetadataAsync(string fileSystemName, string path, IDictionary<string, string> metadata, string? leaseId = null, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        if (metadata == null) throw new ArgumentNullException(nameof(metadata));
        await StorageRequestExecutor.ExecuteAsync(
            () => target.SetMetadataAsync(metadata, LeaseConditions.For(leaseId), cancellationToken),
            $"Failed to set the metadata of '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task SetFileHttpHeadersAsync(string fileSystemName, string filePath, PathHttpHeaders headers, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        if (headers == null) throw new ArgumentNullException(nameof(headers));
        await StorageRequestExecutor.ExecuteAsync(
            () => file.SetHttpHeadersAsync(headers, LeaseConditions.For(leaseId), cancellationToken),
            $"Failed to set the headers of file '{filePath}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IDictionary<string, string>> GetPathTagsAsync(string fileSystemName, string path, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => target.GetTagsAsync(cancellationToken: cancellationToken),
            $"Failed to get the tags of '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, string>(response.Value.Tags);
    }

    /// <inheritdoc/>
    public async Task SetPathTagsAsync(string fileSystemName, string path, IDictionary<string, string> tags, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        if (tags == null) throw new ArgumentNullException(nameof(tags));
        if (tags.Count > MaxTags) throw new ArgumentException($"A path has at most {MaxTags} tags.", nameof(tags));
        await StorageRequestExecutor.ExecuteAsync(
            () => target.SetTagsAsync(tags, cancellationToken: cancellationToken),
            $"Failed to set the tags of '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }
}
