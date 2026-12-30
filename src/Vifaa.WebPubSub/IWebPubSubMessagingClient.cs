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
    Task SendToAllAsync(WebPubSubOutgoingMessage message, IEnumerable<string>? excludedConnectionIds = null, CancellationToken cancellationToken = default);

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
    Task SendToGroupAsync(string groupName, WebPubSubOutgoingMessage message, IEnumerable<string>? excludedConnectionIds = null, CancellationToken cancellationToken = default);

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
}
