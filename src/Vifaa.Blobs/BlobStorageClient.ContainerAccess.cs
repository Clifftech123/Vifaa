namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/define-stored-access-policy
    private const int MaxStoredAccessPolicies = 5;

    /// <inheritdoc/>
    public async Task<BlobContainerAccessPolicy> GetContainerAccessPolicyAsync(string containerName, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => container.GetAccessPolicyAsync(cancellationToken: cancellationToken),
            $"Failed to get the access policy of container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task SetContainerAccessPolicyAsync(string containerName, IEnumerable<BlobSignedIdentifier> policies, PublicAccessType publicAccess = PublicAccessType.None, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        if (policies == null) throw new ArgumentNullException(nameof(policies));
        var list = policies.ToList();
        if (list.Count > MaxStoredAccessPolicies)
            throw new ArgumentException($"A container has at most {MaxStoredAccessPolicies} stored access policies.", nameof(policies));
        await StorageRequestExecutor.ExecuteAsync(
            () => container.SetAccessPolicyAsync(publicAccess, list, cancellationToken: cancellationToken),
            $"Failed to set the access policy of container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<BlobDeletedContainer> GetDeletedContainersAsync(CancellationToken cancellationToken = default) =>
        StorageRequestExecutor.StreamAsync(
            _serviceClient.GetBlobContainersAsync(BlobContainerTraits.None, BlobContainerStates.Deleted, cancellationToken: cancellationToken),
            static container => container.IsDeleted == true
                ? new BlobDeletedContainer {
                    Name = container.Name,
                    VersionId = container.VersionId,
                    DeletedOn = container.Properties.DeletedOn,
                    RemainingRetentionDays = container.Properties.RemainingRetentionDays
                }
                : null,
            "Failed to list deleted containers.", cancellationToken);

    /// <inheritdoc/>
    public async Task UndeleteContainerAsync(string containerName, string versionId, CancellationToken cancellationToken = default) {
        GetContainer(containerName);
        Guard.NotBlank(versionId, nameof(versionId));
        await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.UndeleteBlobContainerAsync(containerName, versionId, cancellationToken),
            $"Failed to restore container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }
}
