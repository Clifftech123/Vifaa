namespace Vifaa.Tables;

public partial class TableStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/set-table-acl
    private const int MaxAccessPolicies = 5;

    // Starting slightly in the past tolerates clock differences between machines.
    private static readonly TimeSpan s_clockSkew = TimeSpan.FromMinutes(5);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TableSignedIdentifier>> GetTableAccessPolicyAsync(string tableName, CancellationToken cancellationToken = default) {
        var table = GetTable(tableName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => table.GetAccessPoliciesAsync(cancellationToken),
            $"Failed to get the access policy of table '{tableName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.ToList();
    }

    /// <inheritdoc/>
    public async Task SetTableAccessPolicyAsync(string tableName, IEnumerable<TableSignedIdentifier> policies, CancellationToken cancellationToken = default) {
        var table = GetTable(tableName);
        if (policies == null) throw new ArgumentNullException(nameof(policies));
        var list = policies.ToList();
        if (list.Count > MaxAccessPolicies)
            throw new ArgumentException($"A table has at most {MaxAccessPolicies} stored access policies.", nameof(policies));
        if (list.Any(policy => policy == null || string.IsNullOrWhiteSpace(policy.Id)))
            throw new ArgumentException("Every policy needs an id.", nameof(policies));
        await StorageRequestExecutor.ExecuteAsync(
            () => table.SetAccessPolicyAsync(list, cancellationToken),
            $"Failed to set the access policy of table '{tableName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TableServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetPropertiesAsync(cancellationToken),
            "Failed to get the Table service settings.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task SetServicePropertiesAsync(TableServiceProperties properties, CancellationToken cancellationToken = default) {
        if (properties == null) throw new ArgumentNullException(nameof(properties));
        await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.SetPropertiesAsync(properties, cancellationToken),
            "Failed to set the Table service settings.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TableServiceStatistics> GetServiceStatisticsAsync(CancellationToken cancellationToken = default) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetStatisticsAsync(cancellationToken),
            "Failed to get the Table service statistics.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public Uri GenerateTableSasUri(string tableName, TimeSpan expiresIn, TableAccessPermissions permissions = TableAccessPermissions.Read, string? partitionKey = null) {
        var table = GetTable(tableName);
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        if (permissions == TableAccessPermissions.None)
            throw new ArgumentException("Grant at least one permission.", nameof(permissions));
        if (partitionKey != null) Guard.NotBlank(partitionKey, nameof(partitionKey));

        var now = DateTimeOffset.UtcNow;
        var builder = new TableSasBuilder(tableName, ToSasPermissions(permissions), now + expiresIn) {
            StartsOn = now - s_clockSkew,
            // The local emulator uses plain HTTP. Real accounts should never send a link that way.
            Protocol = table.Uri.Scheme == Uri.UriSchemeHttps ? TableSasProtocol.Https : TableSasProtocol.HttpsAndHttp,
            // The same key at both ends limits the link to that one partition.
            PartitionKeyStart = partitionKey,
            PartitionKeyEnd = partitionKey
        };
        return Sign(() => table.GenerateSasUri(builder));
    }

    /// <inheritdoc/>
    public Uri GenerateAccountSasUri(TimeSpan expiresIn, TableAccountSasPermissions permissions, TableAccountSasResourceTypes resourceTypes) {
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        return Sign(() => _serviceClient.GenerateSasUri(permissions, resourceTypes, DateTimeOffset.UtcNow + expiresIn));
    }

    // The SDK can only sign with the account key. Say so in the same words as the other Vifaa storage clients.
    private static Uri Sign(Func<Uri> generate) {
        try {
            return generate();
        }
        catch (InvalidOperationException error) {
            throw new InvalidOperationException("Creating a SAS link needs a client that signs in with the storage account key.", error);
        }
    }

    private static TableSasPermissions ToSasPermissions(TableAccessPermissions permissions) {
        TableSasPermissions result = default;
        if (permissions.HasFlag(TableAccessPermissions.Read)) result |= TableSasPermissions.Read;
        if (permissions.HasFlag(TableAccessPermissions.Add)) result |= TableSasPermissions.Add;
        if (permissions.HasFlag(TableAccessPermissions.Update)) result |= TableSasPermissions.Update;
        if (permissions.HasFlag(TableAccessPermissions.Delete)) result |= TableSasPermissions.Delete;
        return result;
    }
}
