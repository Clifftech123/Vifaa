namespace Vifaa.WebPubSub;

public partial class WebPubSubMessagingClient {
    /// <summary>
    /// The <see cref="AddUserToGroupAsync"/> operation puts the connections of a user in a group.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group: up to 1024 characters, without <c>/</c>, <c>\</c>, <c>?</c> or <c>#</c>.
    /// </param>
    /// <param name="userId">
    /// The user, as set in <see cref="WebPubSubClientAccessOptions.UserId"/>. It cannot have <c>/</c>, <c>\</c>,
    /// <c>?</c> or <c>#</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service has made the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task AddUserToGroupAsync(string groupName, string userId, CancellationToken cancellationToken = default) {
        RequireMember(groupName, userId, nameof(userId));
        return ChangeAsync(context => _serviceClient.AddUserToGroupAsync(groupName, userId, context),
            $"Failed to add a user to group '{groupName}'.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="RemoveUserFromGroupAsync"/> operation takes a user out of a group.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group: up to 1024 characters, without <c>/</c>, <c>\</c>, <c>?</c> or <c>#</c>.
    /// </param>
    /// <param name="userId">
    /// The user, as set in <see cref="WebPubSubClientAccessOptions.UserId"/>. It cannot have <c>/</c>, <c>\</c>,
    /// <c>?</c> or <c>#</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service has made the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task RemoveUserFromGroupAsync(string groupName, string userId, CancellationToken cancellationToken = default) {
        RequireMember(groupName, userId, nameof(userId));
        return ChangeAsync(context => _serviceClient.RemoveUserFromGroupAsync(groupName, userId, context),
            $"Failed to remove a user from group '{groupName}'.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="RemoveUserFromAllGroupsAsync"/> operation takes a user out of every group of the hub.
    /// </summary>
    /// <param name="userId">
    /// The user, as set in <see cref="WebPubSubClientAccessOptions.UserId"/>. It cannot have <c>/</c>, <c>\</c>,
    /// <c>?</c> or <c>#</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service has made the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task RemoveUserFromAllGroupsAsync(string userId, CancellationToken cancellationToken = default) {
        Guard.Identifier(userId, nameof(userId));
        return ChangeAsync(context => _serviceClient.RemoveUserFromAllGroupsAsync(userId, context),
            "Failed to remove a user from all groups.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="AddConnectionToGroupAsync"/> operation puts one connection in a group. It fails if the
    /// service does not know the connection.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group: up to 1024 characters, without <c>/</c>, <c>\</c>, <c>?</c> or <c>#</c>.
    /// </param>
    /// <param name="connectionId">
    /// The identifier that the service gave the connection.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service has made the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task AddConnectionToGroupAsync(string groupName, string connectionId, CancellationToken cancellationToken = default) {
        RequireMember(groupName, connectionId, nameof(connectionId));
        return ChangeAsync(context => _serviceClient.AddConnectionToGroupAsync(groupName, connectionId, context),
            $"Failed to add a connection to group '{groupName}'.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="RemoveConnectionFromGroupAsync"/> operation takes one connection out of a group.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group: up to 1024 characters, without <c>/</c>, <c>\</c>, <c>?</c> or <c>#</c>.
    /// </param>
    /// <param name="connectionId">
    /// The identifier that the service gave the connection.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service has made the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task RemoveConnectionFromGroupAsync(string groupName, string connectionId, CancellationToken cancellationToken = default) {
        RequireMember(groupName, connectionId, nameof(connectionId));
        return ChangeAsync(context => _serviceClient.RemoveConnectionFromGroupAsync(groupName, connectionId, context),
            $"Failed to remove a connection from group '{groupName}'.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="RemoveConnectionFromAllGroupsAsync"/> operation takes one connection out of every group of
    /// the hub.
    /// </summary>
    /// <param name="connectionId">
    /// The identifier that the service gave the connection.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service has made the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task RemoveConnectionFromAllGroupsAsync(string connectionId, CancellationToken cancellationToken = default) {
        Guard.Identifier(connectionId, nameof(connectionId));
        return ChangeAsync(context => _serviceClient.RemoveConnectionFromAllGroupsAsync(connectionId, context),
            "Failed to remove a connection from all groups.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="GetGroupConnectionsAsync"/> operation returns an async sequence of the connections in a
    /// group. The sequence is empty when the group has none. Each enumeration asks the service again.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group: up to 1024 characters, without <c>/</c>, <c>\</c>, <c>?</c> or <c>#</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="WebPubSubGroupConnection"/> values.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public IAsyncEnumerable<WebPubSubGroupConnection> GetGroupConnectionsAsync(string groupName, CancellationToken cancellationToken = default) {
        WebPubSubNames.Group(groupName, nameof(groupName));
        return WebPubSubRequestExecutor.StreamAsync(
            () => _serviceClient.ListConnectionsInGroupAsync(groupName),
            WebPubSubGroupConnectionMapper.ToWebPubSubGroupConnection,
            $"Failed to list the connections of group '{groupName}'.",
            cancellationToken);
    }

    private static void RequireMember(string groupName, string memberId, string memberParameterName) {
        WebPubSubNames.Group(groupName, nameof(groupName));
        Guard.Identifier(memberId, memberParameterName);
    }
}
