namespace Vifaa.CosmosDB;

public partial class CosmosManagementClient {
    /// <inheritdoc/>
    public async Task<UserProperties> UpsertUserAsync(string databaseName, string userId, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        Guard.Identifier(userId, nameof(userId));
        var response = await CosmosRequestExecutor.ExecuteAsync(() => database.UpsertUserAsync(userId, cancellationToken: cancellationToken),
            $"Failed to write user '{userId}' of database '{databaseName}'.").ConfigureAwait(false);
        return response.Resource;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteUserAsync(string databaseName, string userId, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        Guard.Identifier(userId, nameof(userId));
        try {
            await CosmosRequestExecutor.ExecuteAsync(() => database.GetUser(userId).DeleteAsync(cancellationToken: cancellationToken),
                $"Failed to delete user '{userId}' of database '{databaseName}'.").ConfigureAwait(false);
            return true;
        }
        catch (AzureServiceException error) when (IsNotFound(error)) {
            return false;
        }
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<UserProperties> GetUsersAsync(string databaseName, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        return ReadAllAsync(() => database.GetUserQueryIterator<UserProperties>(), $"Failed to list the users of database '{databaseName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<PermissionProperties> UpsertPermissionAsync(string databaseName, string userId, PermissionProperties permission, TimeSpan? tokenLifetime = null, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        Guard.Identifier(userId, nameof(userId));
        if (permission == null) throw new ArgumentNullException(nameof(permission));
        if (tokenLifetime is { } lifetime && (lifetime < s_minTokenLifetime || lifetime > s_maxTokenLifetime))
            throw new ArgumentOutOfRangeException(nameof(tokenLifetime), lifetime, "Use 10 minutes to 24 hours.");
        var response = await CosmosRequestExecutor.ExecuteAsync(
            () => database.GetUser(userId).UpsertPermissionAsync(permission, (int?)tokenLifetime?.TotalSeconds, cancellationToken: cancellationToken),
            $"Failed to write permission '{permission.Id}' of user '{userId}'.").ConfigureAwait(false);
        return response.Resource;
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<PermissionProperties> GetPermissionsAsync(string databaseName, string userId, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        Guard.Identifier(userId, nameof(userId));
        return ReadAllAsync(() => database.GetUser(userId).GetPermissionQueryIterator<PermissionProperties>(),
            $"Failed to list the permissions of user '{userId}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> DeletePermissionAsync(string databaseName, string userId, string permissionId, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        Guard.Identifier(userId, nameof(userId));
        Guard.Identifier(permissionId, nameof(permissionId));
        try {
            await CosmosRequestExecutor.ExecuteAsync(() => database.GetUser(userId).GetPermission(permissionId).DeleteAsync(cancellationToken: cancellationToken),
                $"Failed to delete permission '{permissionId}' of user '{userId}'.").ConfigureAwait(false);
            return true;
        }
        catch (AzureServiceException error) when (IsNotFound(error)) {
            return false;
        }
    }

    // https://learn.microsoft.com/azure/cosmos-db/secure-access-to-data#permissions
    private static readonly TimeSpan s_minTokenLifetime = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan s_maxTokenLifetime = TimeSpan.FromHours(24);
}
