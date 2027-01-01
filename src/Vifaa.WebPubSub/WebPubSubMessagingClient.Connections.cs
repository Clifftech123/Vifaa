using Azure;

namespace Vifaa.WebPubSub;

public partial class WebPubSubMessagingClient {
    /// <inheritdoc/>
    public Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken = default) {
        Guard.Identifier(userId, nameof(userId));
        return CheckAsync(context => _serviceClient.UserExistsAsync(userId, context),
            "Failed to check whether a user is connected.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> ConnectionExistsAsync(string connectionId, CancellationToken cancellationToken = default) {
        Guard.Identifier(connectionId, nameof(connectionId));
        return CheckAsync(context => _serviceClient.ConnectionExistsAsync(connectionId, context),
            "Failed to check whether a connection is open.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> GroupExistsAsync(string groupName, CancellationToken cancellationToken = default) {
        WebPubSubNames.Group(groupName, nameof(groupName));
        return CheckAsync(context => _serviceClient.GroupExistsAsync(groupName, context),
            $"Failed to check whether group '{groupName}' has connections.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task CloseConnectionAsync(string connectionId, string? reason = null, CancellationToken cancellationToken = default) {
        Guard.Identifier(connectionId, nameof(connectionId));
        return ChangeAsync(context => _serviceClient.CloseConnectionAsync(connectionId, reason, context),
            "Failed to close a connection.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task CloseUserConnectionsAsync(string userId, IEnumerable<string>? excludedConnectionIds = null, string? reason = null, CancellationToken cancellationToken = default) {
        Guard.Identifier(userId, nameof(userId));
        var excluded = Excluded(excludedConnectionIds);
        return ChangeAsync(context => _serviceClient.CloseUserConnectionsAsync(userId, excluded, reason, context),
            "Failed to close the connections of a user.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task CloseGroupConnectionsAsync(string groupName, IEnumerable<string>? excludedConnectionIds = null, string? reason = null, CancellationToken cancellationToken = default) {
        WebPubSubNames.Group(groupName, nameof(groupName));
        var excluded = Excluded(excludedConnectionIds);
        return ChangeAsync(context => _serviceClient.CloseGroupConnectionsAsync(groupName, excluded, reason, context),
            $"Failed to close the connections of group '{groupName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task CloseAllConnectionsAsync(IEnumerable<string>? excludedConnectionIds = null, string? reason = null, CancellationToken cancellationToken = default) {
        var excluded = Excluded(excludedConnectionIds);
        return ChangeAsync(context => _serviceClient.CloseAllConnectionsAsync(excluded, reason, context),
            "Failed to close all connections.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task AddConnectionsToGroupsAsync(IEnumerable<string> groupNames, string? filter = null, CancellationToken cancellationToken = default) {
        var groups = WebPubSubNames.All(groupNames, WebPubSubNames.Group, nameof(groupNames));
        RequireFilter(filter);
        return groups.Count == 0 ? Task.CompletedTask : ChangeAsync(context => _serviceClient.AddConnectionsToGroupsAsync(groups, filter, context),
            "Failed to add connections to groups.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task RemoveConnectionsFromGroupsAsync(IEnumerable<string> groupNames, string? filter = null, CancellationToken cancellationToken = default) {
        var groups = WebPubSubNames.All(groupNames, WebPubSubNames.Group, nameof(groupNames));
        RequireFilter(filter);
        return groups.Count == 0 ? Task.CompletedTask : ChangeAsync(context => _serviceClient.RemoveConnectionsFromGroupsAsync(groups, filter, context),
            "Failed to remove connections from groups.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task GrantPermissionAsync(string connectionId, WebPubSubConnectionPermission permission, string? groupName = null, CancellationToken cancellationToken = default) {
        var sdkPermission = RequirePermission(connectionId, permission, groupName);
        return ChangeAsync(context => _serviceClient.GrantPermissionAsync(sdkPermission, connectionId, groupName, context),
            "Failed to grant a permission to a connection.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task RevokePermissionAsync(string connectionId, WebPubSubConnectionPermission permission, string? groupName = null, CancellationToken cancellationToken = default) {
        var sdkPermission = RequirePermission(connectionId, permission, groupName);
        return ChangeAsync(context => _serviceClient.RevokePermissionAsync(sdkPermission, connectionId, groupName, context),
            "Failed to revoke a permission of a connection.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> HasPermissionAsync(string connectionId, WebPubSubConnectionPermission permission, string? groupName = null, CancellationToken cancellationToken = default) {
        var sdkPermission = RequirePermission(connectionId, permission, groupName);
        return CheckAsync(context => _serviceClient.CheckPermissionAsync(sdkPermission, connectionId, groupName, context),
            "Failed to check a permission of a connection.", cancellationToken);
    }

    // No group means the permission applies to every group.
    private static WebPubSubPermission RequirePermission(string connectionId, WebPubSubConnectionPermission permission, string? groupName) {
        Guard.Identifier(connectionId, nameof(connectionId));
        if (groupName != null) WebPubSubNames.Group(groupName, nameof(groupName));
        return permission switch {
            WebPubSubConnectionPermission.SendToGroup => WebPubSubPermission.SendToGroup,
            WebPubSubConnectionPermission.JoinLeaveGroup => WebPubSubPermission.JoinLeaveGroup,
            _ => throw new ArgumentOutOfRangeException(nameof(permission), permission, "Use one of the WebPubSubConnectionPermission values.")
        };
    }

    private Task<bool> CheckAsync(Func<RequestContext, Task<Response<bool>>> request, string failureMessage, CancellationToken cancellationToken) =>
        WebPubSubRequestExecutor.ExecuteAsync(async () =>
            (await request(new RequestContext { CancellationToken = cancellationToken }).ConfigureAwait(false)).Value,
            failureMessage, cancellationToken);
}
