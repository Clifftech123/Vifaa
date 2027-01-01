namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    // A user delegation key, and so a link signed with it, lasts at most 7 days.
    private static readonly TimeSpan s_maxUserDelegation = TimeSpan.FromDays(7);

    /// <inheritdoc/>
    public async Task<BlobServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetPropertiesAsync(cancellationToken),
            "Failed to get the Blob service settings.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task SetServicePropertiesAsync(BlobServiceProperties properties, CancellationToken cancellationToken = default) {
        if (properties == null) throw new ArgumentNullException(nameof(properties));
        await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.SetPropertiesAsync(properties, cancellationToken),
            "Failed to set the Blob service settings.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BlobAccountDetails> GetAccountDetailsAsync(CancellationToken cancellationToken = default) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetAccountInfoAsync(cancellationToken),
            "Failed to get the account details.", cancellationToken).ConfigureAwait(false);
        return new BlobAccountDetails {
            SkuName = response.Value.SkuName.ToString(),
            AccountKind = response.Value.AccountKind.ToString(),
            IsHierarchicalNamespaceEnabled = response.Value.IsHierarchicalNamespaceEnabled
        };
    }

    /// <inheritdoc/>
    public Uri GenerateAccountSasUri(TimeSpan expiresIn, AccountSasPermissions permissions, AccountSasResourceTypes resourceTypes) {
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        EnsureCanSign(_serviceClient.CanGenerateAccountSasUri);
        return _serviceClient.GenerateAccountSasUri(permissions, DateTimeOffset.UtcNow + expiresIn, resourceTypes);
    }

    /// <inheritdoc/>
    public async Task<Uri> GenerateBlobUserDelegationSasUriAsync(string containerName, string blobName, TimeSpan expiresIn, BlobAccessPermissions permissions = BlobAccessPermissions.Read, CancellationToken cancellationToken = default) {
        var blob = GetBlob(containerName, blobName);
        var builder = CreateUserDelegationBuilder(containerName, blobName, expiresIn, permissions, blob.Uri);
        var key = await GetUserDelegationKeyAsync(builder.ExpiresOn, cancellationToken).ConfigureAwait(false);
        return blob.GenerateUserDelegationSasUri(builder, key);
    }

    /// <inheritdoc/>
    public async Task<Uri> GenerateContainerUserDelegationSasUriAsync(string containerName, TimeSpan expiresIn, BlobAccessPermissions permissions = BlobAccessPermissions.Read, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        var builder = CreateUserDelegationBuilder(containerName, blobName: null, expiresIn, permissions, container.Uri);
        var key = await GetUserDelegationKeyAsync(builder.ExpiresOn, cancellationToken).ConfigureAwait(false);
        return container.GenerateUserDelegationSasUri(builder, key);
    }

    /// <inheritdoc/>
    public async Task<Stream> QueryBlobAsync(string containerName, string blobName, string query, BlobQueryOptions? options = null, CancellationToken cancellationToken = default) {
        var blob = GetBlockBlob(containerName, blobName);
        Guard.NotBlank(query, nameof(query));
        var failure = $"Failed to query blob '{blobName}' in container '{containerName}'.";
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => blob.QueryAsync(query, options, cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        return new StorageReadStream(response.Value.Content, failure);
    }

    private static BlobSasBuilder CreateUserDelegationBuilder(string containerName, string? blobName, TimeSpan expiresIn, BlobAccessPermissions permissions, Uri address) {
        if (expiresIn > s_maxUserDelegation)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), expiresIn, "A user delegation link lasts at most 7 days.");
        return BlobSasBuilderFactory.Create(containerName, blobName, expiresIn, permissions, address.Scheme == Uri.UriSchemeHttps);
    }

    private async Task<UserDelegationKey> GetUserDelegationKeyAsync(DateTimeOffset expiresOn, CancellationToken cancellationToken) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetUserDelegationKeyAsync(DateTimeOffset.UtcNow.AddMinutes(-5), expiresOn, cancellationToken),
            "Failed to get a user delegation key. It needs a client that signs in with an identity.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }
}
