namespace Vifaa.Queues;

public partial class QueueStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/set-queue-acl
    private const int MaxAccessPolicies = 5;

    // A user delegation key, and so a link signed with it, lasts at most 7 days.
    private static readonly TimeSpan s_maxUserDelegation = TimeSpan.FromDays(7);

    // Starting slightly in the past tolerates clock differences between machines.
    private static readonly TimeSpan s_clockSkew = TimeSpan.FromMinutes(5);

    /// <inheritdoc/>
    public async Task<IDictionary<string, string>> GetQueueMetadataAsync(string queueName, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.GetPropertiesAsync(cancellationToken),
            $"Failed to get the metadata of queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, string>(response.Value.Metadata, StringComparer.OrdinalIgnoreCase);
    }

    /// <inheritdoc/>
    public async Task SetQueueMetadataAsync(string queueName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        if (metadata == null) throw new ArgumentNullException(nameof(metadata));
        await StorageRequestExecutor.ExecuteAsync(
            () => queue.SetMetadataAsync(metadata, cancellationToken),
            $"Failed to set the metadata of queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<QueueSignedIdentifier>> GetQueueAccessPolicyAsync(string queueName, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.GetAccessPolicyAsync(cancellationToken),
            $"Failed to get the access policy of queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.ToList();
    }

    /// <inheritdoc/>
    public async Task SetQueueAccessPolicyAsync(string queueName, IEnumerable<QueueSignedIdentifier> policies, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        if (policies == null) throw new ArgumentNullException(nameof(policies));
        var list = policies.ToList();
        if (list.Count > MaxAccessPolicies)
            throw new ArgumentException($"A queue has at most {MaxAccessPolicies} stored access policies.", nameof(policies));
        if (list.Any(policy => policy == null || string.IsNullOrWhiteSpace(policy.Id)))
            throw new ArgumentException("Every policy needs an id.", nameof(policies));
        await StorageRequestExecutor.ExecuteAsync(
            () => queue.SetAccessPolicyAsync(list, cancellationToken),
            $"Failed to set the access policy of queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<QueueServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetPropertiesAsync(cancellationToken),
            "Failed to get the Queue service settings.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task SetServicePropertiesAsync(QueueServiceProperties properties, CancellationToken cancellationToken = default) {
        if (properties == null) throw new ArgumentNullException(nameof(properties));
        await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.SetPropertiesAsync(properties, cancellationToken),
            "Failed to set the Queue service settings.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<QueueServiceStatistics> GetServiceStatisticsAsync(CancellationToken cancellationToken = default) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetStatisticsAsync(cancellationToken),
            "Failed to get the Queue service statistics.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public Uri GenerateQueueSasUri(string queueName, TimeSpan expiresIn, QueueAccessPermissions permissions = QueueAccessPermissions.Read) {
        var queue = GetQueue(queueName);
        var builder = CreateSasBuilder(queueName, expiresIn, permissions, queue.Uri);
        EnsureCanSign(queue.CanGenerateSasUri);
        return queue.GenerateSasUri(builder);
    }

    /// <inheritdoc/>
    public Uri GenerateAccountSasUri(TimeSpan expiresIn, AccountSasPermissions permissions, AccountSasResourceTypes resourceTypes) {
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        EnsureCanSign(_serviceClient.CanGenerateAccountSasUri);
        return _serviceClient.GenerateAccountSasUri(permissions, DateTimeOffset.UtcNow + expiresIn, resourceTypes);
    }

    /// <inheritdoc/>
    public async Task<Uri> GenerateQueueUserDelegationSasUriAsync(string queueName, TimeSpan expiresIn, QueueAccessPermissions permissions = QueueAccessPermissions.Read, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        if (expiresIn > s_maxUserDelegation)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), expiresIn, "A user delegation link lasts at most 7 days.");
        var builder = CreateSasBuilder(queueName, expiresIn, permissions, queue.Uri);
        var key = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetUserDelegationKeyAsync(DateTimeOffset.UtcNow - s_clockSkew, builder.ExpiresOn, cancellationToken),
            "Failed to get a user delegation key. It needs a client that signs in with an identity.", cancellationToken).ConfigureAwait(false);
        return queue.GenerateUserDelegationSasUri(builder, key.Value);
    }

    private static QueueSasBuilder CreateSasBuilder(string queueName, TimeSpan expiresIn, QueueAccessPermissions permissions, Uri address) {
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        if (permissions == QueueAccessPermissions.None)
            throw new ArgumentException("Grant at least one permission.", nameof(permissions));
        var now = DateTimeOffset.UtcNow;
        var builder = new QueueSasBuilder {
            QueueName = queueName,
            StartsOn = now - s_clockSkew,
            ExpiresOn = now + expiresIn,
            // The local emulator uses plain HTTP. Real accounts should never send a link that way.
            Protocol = address.Scheme == Uri.UriSchemeHttps ? SasProtocol.Https : SasProtocol.HttpsAndHttp
        };
        QueueSasPermissions sas = default;
        if (permissions.HasFlag(QueueAccessPermissions.Read)) sas |= QueueSasPermissions.Read;
        if (permissions.HasFlag(QueueAccessPermissions.Add)) sas |= QueueSasPermissions.Add;
        if (permissions.HasFlag(QueueAccessPermissions.Update)) sas |= QueueSasPermissions.Update;
        if (permissions.HasFlag(QueueAccessPermissions.Process)) sas |= QueueSasPermissions.Process;
        builder.SetPermissions(sas);
        return builder;
    }

    private static void EnsureCanSign(bool canSign) {
        if (!canSign)
            throw new InvalidOperationException("Creating a SAS link needs a client that signs in with the storage account key.");
    }
}
