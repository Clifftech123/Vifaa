namespace Vifaa.WebPubSub;

/// <summary>Manages the groups of an Azure Web PubSub hub and sends messages to connected clients.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddWebPubSubMessaging(...)</c> and inject this interface. One registration works with one hub.</para>
/// <para>This is the server side: the clients themselves connect with the address from <see cref="GetClientAccessUriAsync"/>. That address is a secret. Vifaa never writes it, or the access key, to a log or an exception.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/webpubsub.md">the Vifaa Web PubSub guide</see>.</para>
/// </remarks>
public interface IWebPubSubMessagingClient {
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
    Task AddUserToGroupAsync(string groupName, string userId, CancellationToken cancellationToken = default);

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
    Task RemoveUserFromGroupAsync(string groupName, string userId, CancellationToken cancellationToken = default);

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
    Task RemoveUserFromAllGroupsAsync(string userId, CancellationToken cancellationToken = default);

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
    Task AddConnectionToGroupAsync(string groupName, string connectionId, CancellationToken cancellationToken = default);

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
    Task RemoveConnectionFromGroupAsync(string groupName, string connectionId, CancellationToken cancellationToken = default);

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
    Task RemoveConnectionFromAllGroupsAsync(string connectionId, CancellationToken cancellationToken = default);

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
    IAsyncEnumerable<WebPubSubGroupConnection> GetGroupConnectionsAsync(string groupName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToAllAsync"/> operation broadcasts a message to every connection of the hub.
    /// </summary>
    /// <param name="message">
    /// The <see cref="WebPubSubOutgoingMessage"/> to send.
    /// </param>
    /// <param name="excludedConnectionIds">
    /// Optional. Connections that do not get the message, such as the one it came from.
    /// </param>
    /// <param name="filter">
    /// Optional. An OData filter, such as <c>userId ne 'ama'</c> or <c>'sales' in groups</c>. Only the
    /// connections it matches get the message.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service has accepted the message.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// A successful call means the service accepted the message, not that a client received it. A request that is
    /// retried can deliver the message twice.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SendToAllAsync(WebPubSubOutgoingMessage message, IEnumerable<string>? excludedConnectionIds = null, string? filter = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToGroupAsync"/> operation broadcasts a message to every connection in a group.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group: up to 1024 characters, without <c>/</c>, <c>\</c>, <c>?</c> or <c>#</c>.
    /// </param>
    /// <param name="message">
    /// The <see cref="WebPubSubOutgoingMessage"/> to send.
    /// </param>
    /// <param name="excludedConnectionIds">
    /// Optional. Connections that do not get the message, such as the one it came from.
    /// </param>
    /// <param name="filter">
    /// Optional. An OData filter, such as <c>userId ne 'ama'</c> or <c>'sales' in groups</c>. Only the
    /// connections it matches get the message.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service has accepted the message.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// A successful call means the service accepted the message, not that a client received it. A request that is
    /// retried can deliver the message twice.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SendToGroupAsync(string groupName, WebPubSubOutgoingMessage message, IEnumerable<string>? excludedConnectionIds = null, string? filter = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetClientAccessUriAsync"/> operation creates the address a client uses to connect to the hub.
    /// The address is a secret. With an access key it is made locally; otherwise the service is asked for it.
    /// </summary>
    /// <param name="options">
    /// Optional. The user, roles, groups and lifetime of the connection. Without it the connection has no user,
    /// no roles and no groups, and the address works for 1 hour.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="WebPubSubClientAccessUri"/> with the address.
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
    Task<WebPubSubClientAccessUri> GetClientAccessUriAsync(WebPubSubClientAccessOptions? options = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToUserAsync"/> operation sends a message to every connection of a user.
    /// </summary>
    /// <param name="userId">
    /// The id of the user.
    /// </param>
    /// <param name="message">
    /// The message, made with <see cref="WebPubSubOutgoingMessage"/>.
    /// </param>
    /// <param name="filter">
    /// Optional. An OData filter, such as <c>userId ne 'ama'</c>. Only the connections it matches are affected.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the message.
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
    Task SendToUserAsync(string userId, WebPubSubOutgoingMessage message, string? filter = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToConnectionAsync"/> operation sends a message to one connection.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection.
    /// </param>
    /// <param name="message">
    /// The message, made with <see cref="WebPubSubOutgoingMessage"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the message.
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
    Task SendToConnectionAsync(string connectionId, WebPubSubOutgoingMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UserExistsAsync"/> operation checks whether a user has at least one open connection.
    /// </summary>
    /// <param name="userId">
    /// The id of the user.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> when the user is connected; otherwise <c>false</c>.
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
    Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ConnectionExistsAsync"/> operation checks whether a connection is open.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> when the connection is open; otherwise <c>false</c>.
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
    Task<bool> ConnectionExistsAsync(string connectionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GroupExistsAsync"/> operation checks whether a group has at least one connection.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> when the group has a connection; otherwise <c>false</c>.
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
    Task<bool> GroupExistsAsync(string groupName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CloseConnectionAsync"/> operation closes one connection.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection.
    /// </param>
    /// <param name="reason">
    /// Optional. Why it was closed. The client receives it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the connection is closed.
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
    Task CloseConnectionAsync(string connectionId, string? reason = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CloseUserConnectionsAsync"/> operation closes every connection of a user, such as when the
    /// user signs out.
    /// </summary>
    /// <param name="userId">
    /// The id of the user.
    /// </param>
    /// <param name="excludedConnectionIds">
    /// Optional. The connections to leave out.
    /// </param>
    /// <param name="reason">
    /// Optional. Why the connections were closed. The clients receive it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the connections are closed.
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
    Task CloseUserConnectionsAsync(string userId, IEnumerable<string>? excludedConnectionIds = null, string? reason = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CloseGroupConnectionsAsync"/> operation closes every connection in a group.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group.
    /// </param>
    /// <param name="excludedConnectionIds">
    /// Optional. The connections to leave out.
    /// </param>
    /// <param name="reason">
    /// Optional. Why the connections were closed. The clients receive it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the connections are closed.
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
    Task CloseGroupConnectionsAsync(string groupName, IEnumerable<string>? excludedConnectionIds = null, string? reason = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CloseAllConnectionsAsync"/> operation closes every connection of the hub.
    /// </summary>
    /// <param name="excludedConnectionIds">
    /// Optional. The connections to leave out.
    /// </param>
    /// <param name="reason">
    /// Optional. Why the connections were closed. The clients receive it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the connections are closed.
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
    Task CloseAllConnectionsAsync(IEnumerable<string>? excludedConnectionIds = null, string? reason = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AddConnectionsToGroupsAsync"/> operation adds the connections that match a filter to several
    /// groups, in one request.
    /// </summary>
    /// <param name="groupNames">
    /// The names of the groups. An empty list changes nothing.
    /// </param>
    /// <param name="filter">
    /// Optional. An OData filter, such as <c>userId eq 'ama'</c>. Without one, every connection is added.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the connections are in the groups.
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
    Task AddConnectionsToGroupsAsync(IEnumerable<string> groupNames, string? filter = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveConnectionsFromGroupsAsync"/> operation removes the connections that match a filter
    /// from several groups, in one request.
    /// </summary>
    /// <param name="groupNames">
    /// The names of the groups. An empty list changes nothing.
    /// </param>
    /// <param name="filter">
    /// Optional. An OData filter, such as <c>userId eq 'ama'</c>. Without one, every connection is removed.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the connections are out of the groups.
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
    Task RemoveConnectionsFromGroupsAsync(IEnumerable<string> groupNames, string? filter = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GrantPermissionAsync"/> operation lets a connection send to, or join and leave, a group.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection.
    /// </param>
    /// <param name="permission">
    /// The permission.
    /// </param>
    /// <param name="groupName">
    /// Optional. The group the permission is for. Leave it out for every group.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the permission is granted.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="permission"/> is not one of the defined values.
    /// </exception>
    Task GrantPermissionAsync(string connectionId, WebPubSubConnectionPermission permission, string? groupName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RevokePermissionAsync"/> operation takes a granted permission away from a connection.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection.
    /// </param>
    /// <param name="permission">
    /// The permission.
    /// </param>
    /// <param name="groupName">
    /// Optional. The group the permission is for. Leave it out for every group.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the permission is revoked.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="permission"/> is not one of the defined values.
    /// </exception>
    Task RevokePermissionAsync(string connectionId, WebPubSubConnectionPermission permission, string? groupName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="HasPermissionAsync"/> operation checks whether a connection has a permission.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection.
    /// </param>
    /// <param name="permission">
    /// The permission.
    /// </param>
    /// <param name="groupName">
    /// Optional. The group the permission is for. Leave it out for every group.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> when the connection has the permission; otherwise <c>false</c>.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="permission"/> is not one of the defined values.
    /// </exception>
    Task<bool> HasPermissionAsync(string connectionId, WebPubSubConnectionPermission permission, string? groupName = null, CancellationToken cancellationToken = default);
}
