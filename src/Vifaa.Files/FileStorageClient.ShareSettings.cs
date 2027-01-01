namespace Vifaa.Files;

public partial class FileStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/set-share-metadata
    private const int MaxAccessPolicies = 5;

    /// <inheritdoc/>
    public async Task<FileShareDetails> GetShareDetailsAsync(string shareName, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.GetPropertiesAsync(cancellationToken),
            $"Failed to get the properties of file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        var properties = response.Value;
        return new FileShareDetails {
            Name = shareName,
            QuotaInGigabytes = properties.QuotaInGB,
            AccessTier = properties.AccessTier,
            Protocols = properties.Protocols?.ToString(),
            ProvisionedIops = properties.ProvisionedIops,
            ProvisionedBandwidthMiBps = properties.ProvisionedBandwidthMiBps,
            LeaseState = properties.LeaseState?.ToString().ToLowerInvariant(),
            LastModified = properties.LastModified,
            ETag = properties.ETag?.ToString() ?? string.Empty,
            Metadata = new Dictionary<string, string>(properties.Metadata, StringComparer.OrdinalIgnoreCase)
        };
    }

    /// <inheritdoc/>
    public async Task SetShareMetadataAsync(string shareName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        if (metadata == null) throw new ArgumentNullException(nameof(metadata));
        await StorageRequestExecutor.ExecuteAsync(
            () => share.SetMetadataAsync(metadata, cancellationToken),
            $"Failed to set the metadata of file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task SetShareAccessTierAsync(string shareName, ShareAccessTier accessTier, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        var options = new ShareSetPropertiesOptions { AccessTier = accessTier };
        await StorageRequestExecutor.ExecuteAsync(
            () => share.SetPropertiesAsync(options, cancellationToken),
            $"Failed to set the access tier of file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<long> GetShareUsageAsync(string shareName, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.GetStatisticsAsync(cancellationToken),
            $"Failed to get the usage of file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.ShareUsageInBytes;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ShareSignedIdentifier>> GetShareAccessPolicyAsync(string shareName, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.GetAccessPolicyAsync(cancellationToken),
            $"Failed to get the access policy of file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.ToList();
    }

    /// <inheritdoc/>
    public async Task SetShareAccessPolicyAsync(string shareName, IEnumerable<ShareSignedIdentifier> policies, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        if (policies == null) throw new ArgumentNullException(nameof(policies));
        var list = policies.ToList();
        if (list.Count > MaxAccessPolicies)
            throw new ArgumentException($"A share has at most {MaxAccessPolicies} stored access policies.", nameof(policies));
        if (list.Any(policy => policy == null || string.IsNullOrWhiteSpace(policy.Id)))
            throw new ArgumentException("Every policy needs an id.", nameof(policies));
        await StorageRequestExecutor.ExecuteAsync(
            () => share.SetAccessPolicyAsync(list, cancellationToken),
            $"Failed to set the access policy of file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<string> CreateFilePermissionAsync(string shareName, string permission, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        Guard.NotBlank(permission, nameof(permission));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.CreatePermissionAsync(permission, cancellationToken),
            $"Failed to store a file permission in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.FilePermissionKey;
    }

    /// <inheritdoc/>
    public async Task<string> GetFilePermissionAsync(string shareName, string permissionKey, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        Guard.NotBlank(permissionKey, nameof(permissionKey));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => share.GetPermissionAsync(permissionKey, cancellationToken),
            $"Failed to get file permission '{permissionKey}' of share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<FileDeletedShare> GetDeletedSharesAsync(CancellationToken cancellationToken = default) =>
        StorageRequestExecutor.StreamAsync(
            _serviceClient.GetSharesAsync(ShareTraits.None, ShareStates.Deleted, prefix: null, cancellationToken),
            static share => share.IsDeleted == true
                ? new FileDeletedShare {
                    Name = share.Name,
                    VersionId = share.VersionId,
                    DeletedOn = share.Properties?.DeletedOn,
                    RemainingRetentionDays = share.Properties?.RemainingRetentionDays
                }
                : null,
            "Failed to list deleted file shares.",
            cancellationToken);

    /// <inheritdoc/>
    public async Task UndeleteShareAsync(string shareName, string versionId, CancellationToken cancellationToken = default) {
        Guard.ResourceName(shareName, nameof(shareName));
        Guard.NotBlank(versionId, nameof(versionId));
        await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.UndeleteShareAsync(shareName, versionId, cancellationToken),
            $"Failed to restore file share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<ShareServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetPropertiesAsync(cancellationToken),
            "Failed to get the File service settings.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task SetServicePropertiesAsync(ShareServiceProperties properties, CancellationToken cancellationToken = default) {
        if (properties == null) throw new ArgumentNullException(nameof(properties));
        await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.SetPropertiesAsync(properties, cancellationToken),
            "Failed to set the File service settings.", cancellationToken).ConfigureAwait(false);
    }
}
