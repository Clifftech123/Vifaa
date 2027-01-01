namespace Vifaa.SignalR;

public partial class SignalRMessagingClient {
    /// <inheritdoc/>
    public Task AddConnectionToGroupAsync(string groupName, string connectionId, CancellationToken cancellationToken = default) {
        SignalRNames.RequireConnectionId(connectionId);
        SignalRNames.RequireGroupName(groupName);
        return UseHubAsync(hub => hub.Groups.AddToGroupAsync(connectionId, groupName, cancellationToken),
            $"Failed to add a connection to group '{groupName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task RemoveConnectionFromGroupAsync(string groupName, string connectionId, CancellationToken cancellationToken = default) {
        SignalRNames.RequireConnectionId(connectionId);
        SignalRNames.RequireGroupName(groupName);
        return UseHubAsync(hub => hub.Groups.RemoveFromGroupAsync(connectionId, groupName, cancellationToken),
            $"Failed to remove a connection from group '{groupName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task RemoveConnectionFromAllGroupsAsync(string connectionId, CancellationToken cancellationToken = default) {
        SignalRNames.RequireConnectionId(connectionId);
        return UseHubAsync(hub => hub.Groups.RemoveFromAllGroupsAsync(connectionId, cancellationToken),
            "Failed to remove a connection from all groups.", cancellationToken);
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<string> GetGroupConnectionIdsAsync(string groupName, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default) {
        SignalRNames.RequireGroupName(groupName);
        var hub = await UseHubAsync(Task.FromResult, $"Failed to list the connections of group '{groupName}'.", cancellationToken).ConfigureAwait(false);
        var members = hub.Groups.ListConnectionsInGroup(groupName, null, cancellationToken).GetAsyncEnumerator(cancellationToken);
        try {
            while (await SignalRRequestExecutor.ExecuteAsync(() => members.MoveNextAsync().AsTask(),
                       $"Failed to list the connections of group '{groupName}'.", cancellationToken).ConfigureAwait(false)) {
                if (members.Current?.ConnectionId is { Length: > 0 } connectionId) yield return connectionId;
            }
        }
        finally {
            await members.DisposeAsync().ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public Task<bool> GroupExistsAsync(string groupName, CancellationToken cancellationToken = default) {
        SignalRNames.RequireGroupName(groupName);
        return UseHubAsync(hub => hub.ClientManager.GroupExistsAsync(groupName, cancellationToken),
            $"Failed to check whether group '{groupName}' has connections.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> ConnectionExistsAsync(string connectionId, CancellationToken cancellationToken = default) {
        SignalRNames.RequireConnectionId(connectionId);
        return UseHubAsync(hub => hub.ClientManager.ConnectionExistsAsync(connectionId, cancellationToken),
            "Failed to check whether a connection is open.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task CloseConnectionAsync(string connectionId, string? reason = null, CancellationToken cancellationToken = default) {
        SignalRNames.RequireConnectionId(connectionId);
        return UseHubAsync(hub => hub.ClientManager.CloseConnectionAsync(connectionId, reason, cancellationToken),
            "Failed to close a connection.", cancellationToken);
    }
}
