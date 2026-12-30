namespace Vifaa.SignalR;

public partial class SignalRMessagingClient {
    /// <summary>
    /// The <see cref="AddUserToGroupAsync"/> operation puts a user in a group, including the connections the user opens
    /// later. Adding a user twice is not an error.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group. It is case-sensitive and has at most 1024 characters.
    /// </param>
    /// <param name="userId">
    /// The ID of the user: the one the user's clients signed in with.
    /// </param>
    /// <param name="timeToLive">
    /// Optional. How long the user stays in the group: from one second to 365 days, sent in whole seconds.
    /// Zero adds only the connections that are open now. The service keeps the membership for at most one year when
    /// this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the change.
    /// </returns>
    /// <remarks>
    /// Without <c>timeToLive</c>, the service keeps only the 100 groups a user joined last.
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    public Task AddUserToGroupAsync(string groupName, string userId, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default) {
        SignalRNames.RequireUserId(userId);
        SignalRNames.RequireGroupName(groupName);
        // The SDK sends whole seconds, so a fraction of a second would silently become zero.
        if (timeToLive is { } ttl && ttl != TimeSpan.Zero && (ttl < TimeSpan.FromSeconds(1) || ttl > TimeSpan.FromDays(365)))
            throw new ArgumentOutOfRangeException(nameof(timeToLive), "Use zero, or from one second to 365 days.");
        return UseHubAsync(hub => timeToLive == null
                ? hub.UserGroups.AddToGroupAsync(userId, groupName, cancellationToken)
                : hub.UserGroups.AddToGroupAsync(userId, groupName, timeToLive.Value, cancellationToken),
            $"Failed to add a user to group '{groupName}'.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="RemoveUserFromGroupAsync"/> operation takes a user out of a group.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group. It is case-sensitive and has at most 1024 characters.
    /// </param>
    /// <param name="userId">
    /// The ID of the user: the one the user's clients signed in with.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    public Task RemoveUserFromGroupAsync(string groupName, string userId, CancellationToken cancellationToken = default) {
        SignalRNames.RequireUserId(userId);
        SignalRNames.RequireGroupName(groupName);
        return UseHubAsync(hub => hub.UserGroups.RemoveFromGroupAsync(userId, groupName, cancellationToken),
            $"Failed to remove a user from group '{groupName}'.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="RemoveUserFromAllGroupsAsync"/> operation takes a user out of every group of the hub.
    /// </summary>
    /// <param name="userId">
    /// The ID of the user: the one the user's clients signed in with.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    public Task RemoveUserFromAllGroupsAsync(string userId, CancellationToken cancellationToken = default) {
        SignalRNames.RequireUserId(userId);
        return UseHubAsync(hub => hub.UserGroups.RemoveFromAllGroupsAsync(userId, cancellationToken),
            $"Failed to remove a user from all groups.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="IsUserInGroupAsync"/> operation checks whether a user is in a group.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group. It is case-sensitive and has at most 1024 characters.
    /// </param>
    /// <param name="userId">
    /// The ID of the user: the one the user's clients signed in with.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> if the user is in the group; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    public Task<bool> IsUserInGroupAsync(string groupName, string userId, CancellationToken cancellationToken = default) {
        SignalRNames.RequireUserId(userId);
        SignalRNames.RequireGroupName(groupName);
        return UseHubAsync(hub => hub.UserGroups.IsUserInGroup(userId, groupName, cancellationToken),
            $"Failed to check whether a user is in group '{groupName}'.", cancellationToken);
    }
}
