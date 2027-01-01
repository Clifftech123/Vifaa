namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/set-container-acl
    private const int MaxAccessPolicies = 5;

    /// <inheritdoc/>
    public async Task<DataLakeFileSystemDetails> GetFileSystemDetailsAsync(string fileSystemName, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => fileSystem.GetPropertiesAsync(cancellationToken: cancellationToken),
            $"Failed to get the properties of file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        var properties = response.Value;
        return new DataLakeFileSystemDetails {
            Name = fileSystemName,
            PublicAccess = properties.PublicAccess?.ToString() ?? "None",
            LeaseState = properties.LeaseState?.ToString().ToLowerInvariant(),
            HasImmutabilityPolicy = properties.HasImmutabilityPolicy ?? false,
            HasLegalHold = properties.HasLegalHold ?? false,
            LastModified = properties.LastModified,
            ETag = properties.ETag.ToString(),
            Metadata = new Dictionary<string, string>(properties.Metadata, StringComparer.OrdinalIgnoreCase)
        };
    }

    /// <inheritdoc/>
    public async Task SetFileSystemMetadataAsync(string fileSystemName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        if (metadata == null) throw new ArgumentNullException(nameof(metadata));
        await StorageRequestExecutor.ExecuteAsync(
            () => fileSystem.SetMetadataAsync(metadata, cancellationToken: cancellationToken),
            $"Failed to set the metadata of file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<FileSystemAccessPolicy> GetFileSystemAccessPolicyAsync(string fileSystemName, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => fileSystem.GetAccessPolicyAsync(cancellationToken: cancellationToken),
            $"Failed to get the access policy of file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task SetFileSystemAccessPolicyAsync(string fileSystemName, IEnumerable<DataLakeSignedIdentifier> policies, PublicAccessType publicAccess = PublicAccessType.None, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        if (policies == null) throw new ArgumentNullException(nameof(policies));
        var list = policies.ToList();
        if (list.Count > MaxAccessPolicies)
            throw new ArgumentException($"A file system has at most {MaxAccessPolicies} stored access policies.", nameof(policies));
        if (list.Any(policy => policy == null || string.IsNullOrWhiteSpace(policy.Id)))
            throw new ArgumentException("Every policy needs an id.", nameof(policies));
        await StorageRequestExecutor.ExecuteAsync(
            () => fileSystem.SetAccessPolicyAsync(publicAccess, list, cancellationToken: cancellationToken),
            $"Failed to set the access policy of file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<DataLakeDeletedFileSystem> GetDeletedFileSystemsAsync(CancellationToken cancellationToken = default) =>
        StorageRequestExecutor.StreamAsync(
            _serviceClient.GetFileSystemsAsync(FileSystemTraits.None, FileSystemStates.Deleted, prefix: null, cancellationToken),
            static fileSystem => fileSystem.IsDeleted == true
                ? new DataLakeDeletedFileSystem {
                    Name = fileSystem.Name,
                    VersionId = fileSystem.VersionId,
                    DeletedOn = fileSystem.Properties?.DeletedOn,
                    RemainingRetentionDays = fileSystem.Properties?.RemainingRetentionDays
                }
                : null,
            "Failed to list deleted file systems.", cancellationToken);

    /// <inheritdoc/>
    public async Task UndeleteFileSystemAsync(string fileSystemName, string versionId, CancellationToken cancellationToken = default) {
        Guard.ResourceName(fileSystemName, nameof(fileSystemName));
        Guard.NotBlank(versionId, nameof(versionId));
        await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.UndeleteFileSystemAsync(fileSystemName, versionId, cancellationToken),
            $"Failed to restore file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<DataLakeDeletedPath> GetDeletedPathsAsync(string fileSystemName, string? directoryPath = null, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        if (!string.IsNullOrEmpty(directoryPath)) CheckPath(directoryPath!, nameof(directoryPath));
        return StorageRequestExecutor.StreamAsync(
            fileSystem.GetDeletedPathsAsync(string.IsNullOrEmpty(directoryPath) ? null : directoryPath, cancellationToken),
            static path => new DataLakeDeletedPath {
                Path = path.Path,
                DeletionId = path.DeletionId,
                DeletedOn = path.DeletedOn,
                RemainingRetentionDays = path.RemainingRetentionDays
            },
            $"Failed to list the deleted paths of file system '{fileSystemName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task UndeletePathAsync(string fileSystemName, string path, string deletionId, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        CheckPath(path, nameof(path));
        Guard.NotBlank(deletionId, nameof(deletionId));
        await StorageRequestExecutor.ExecuteAsync(
            () => fileSystem.UndeletePathAsync(path, deletionId, cancellationToken),
            $"Failed to restore '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<DataLakeServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetPropertiesAsync(cancellationToken),
            "Failed to get the Data Lake service settings.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task SetServicePropertiesAsync(DataLakeServiceProperties properties, CancellationToken cancellationToken = default) {
        if (properties == null) throw new ArgumentNullException(nameof(properties));
        await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.SetPropertiesAsync(properties, cancellationToken),
            "Failed to set the Data Lake service settings.", cancellationToken).ConfigureAwait(false);
    }
}
