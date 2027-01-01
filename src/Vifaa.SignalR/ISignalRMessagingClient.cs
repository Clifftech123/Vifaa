namespace Vifaa.SignalR;

/// <summary>Sends messages to users and groups through Azure SignalR Service, and manages who is in a group.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddSignalRMessaging(...)</c> and inject this interface.</para>
/// <para>The application needs no SignalR hub of its own. Without one, set the service to serverless mode and give clients what <see cref="NegotiateAsync"/> returns.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/signalr.md">the Vifaa SignalR guide</see>.</para>
/// </remarks>
public interface ISignalRMessagingClient : IAsyncDisposable, IDisposable {
    /// <summary>
    /// The <see cref="SendToUserAsync"/> operation sends a message to every connection of one user.
    /// </summary>
    /// <param name="userId">
    /// The ID of the user: the one the user's clients signed in with.
    /// </param>
    /// <param name="methodName">
    /// The name of the method to call on the clients.
    /// </param>
    /// <param name="message">
    /// The value the method receives. It is sent as JSON.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the message.
    /// </returns>
    /// <remarks>
    /// The service does not report whether anyone received the message.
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
    Task SendToUserAsync(string userId, string methodName, object? message, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToUsersAsync"/> operation sends a message to every connection of several users, with one request
    /// for each user.
    /// </summary>
    /// <param name="userIds">
    /// The IDs of the users. A repeated ID is used once, and an empty list sends nothing.
    /// </param>
    /// <param name="methodName">
    /// The name of the method to call on the clients.
    /// </param>
    /// <param name="message">
    /// The value the method receives. It is sent as JSON.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the messages.
    /// </returns>
    /// <remarks>
    /// The requests run at the same time. When one fails, the others may still be delivered. The service does not report whether anyone received the message.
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
    Task SendToUsersAsync(IEnumerable<string> userIds, string methodName, object? message, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToGroupAsync"/> operation sends a message to every connection in a group.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group. It is case-sensitive and has at most 1024 characters.
    /// </param>
    /// <param name="methodName">
    /// The name of the method to call on the clients.
    /// </param>
    /// <param name="message">
    /// The value the method receives. It is sent as JSON.
    /// </param>
    /// <param name="excludedConnectionIds">
    /// Optional. The connections that do not get the message, such as the one that sent it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the message.
    /// </returns>
    /// <remarks>
    /// The service does not report whether anyone received the message.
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
    Task SendToGroupAsync(string groupName, string methodName, object? message, IEnumerable<string>? excludedConnectionIds = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToGroupsAsync"/> operation sends a message to several groups, with one request for each group.
    /// A connection that is in two of them receives it twice.
    /// </summary>
    /// <param name="groupNames">
    /// The names of the groups. A repeated name is used once, and an empty list sends nothing.
    /// </param>
    /// <param name="methodName">
    /// The name of the method to call on the clients.
    /// </param>
    /// <param name="message">
    /// The value the method receives. It is sent as JSON.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the messages.
    /// </returns>
    /// <remarks>
    /// The requests run at the same time. When one fails, the others may still be delivered. The service does not report whether anyone received the message.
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
    Task SendToGroupsAsync(IEnumerable<string> groupNames, string methodName, object? message, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToAllAsync"/> operation sends a message to every connection of the hub.
    /// </summary>
    /// <param name="methodName">
    /// The name of the method to call on the clients.
    /// </param>
    /// <param name="message">
    /// The value the method receives. It is sent as JSON.
    /// </param>
    /// <param name="excludedConnectionIds">
    /// Optional. The connections that do not get the message, such as the one that sent it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the message.
    /// </returns>
    /// <remarks>
    /// The service does not report whether anyone received the message.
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
    Task SendToAllAsync(string methodName, object? message, IEnumerable<string>? excludedConnectionIds = null, CancellationToken cancellationToken = default);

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
    Task AddUserToGroupAsync(string groupName, string userId, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default);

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
    Task RemoveUserFromGroupAsync(string groupName, string userId, CancellationToken cancellationToken = default);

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
    Task RemoveUserFromAllGroupsAsync(string userId, CancellationToken cancellationToken = default);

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
    Task<bool> IsUserInGroupAsync(string groupName, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UserExistsAsync"/> operation checks whether a user has a connection to the hub now.
    /// </summary>
    /// <param name="userId">
    /// The ID of the user: the one the user's clients signed in with.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> if the user has at least one connection; otherwise <c>false</c>.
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
    Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="NegotiateAsync"/> operation creates the address and access token that a user's client connects
    /// with. Return them from the negotiate endpoint of your application.
    /// </summary>
    /// <param name="userId">
    /// The ID to give the client. Authorize the caller before you pass it: the token lets its holder act as this
    /// user.
    /// </param>
    /// <param name="tokenLifetime">
    /// Optional. How long the token can be used to connect. The default is one hour.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="SignalRClientConnection"/> with the address and the token.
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
    Task<SignalRClientConnection> NegotiateAsync(string userId, TimeSpan? tokenLifetime = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToConnectionAsync"/> operation sends a message to one connection.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection, as the hub gives it to the client.
    /// </param>
    /// <param name="methodName">
    /// The name of the method to call on the clients.
    /// </param>
    /// <param name="message">
    /// The value the method receives. It is sent as JSON.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service accepts the message.
    /// </returns>
    /// <remarks>
    /// The service does not report whether the connection received the message. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs.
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
    Task SendToConnectionAsync(string connectionId, string methodName, object? message, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendToConnectionsAsync"/> operation sends a message to several connections in one request.
    /// </summary>
    /// <param name="connectionIds">
    /// The ids of the connections. An empty list sends nothing.
    /// </param>
    /// <param name="methodName">
    /// The name of the method to call on the clients.
    /// </param>
    /// <param name="message">
    /// The value the method receives. It is sent as JSON.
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
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    Task SendToConnectionsAsync(IEnumerable<string> connectionIds, string methodName, object? message, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AddConnectionToGroupAsync"/> operation adds one connection to a group. The connection leaves
    /// the group when it closes.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group. It is case-sensitive and has at most 1024 characters.
    /// </param>
    /// <param name="connectionId">
    /// The id of the connection, as the hub gives it to the client.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the connection is in the group.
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
    Task AddConnectionToGroupAsync(string groupName, string connectionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveConnectionFromGroupAsync"/> operation removes one connection from a group.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group. It is case-sensitive and has at most 1024 characters.
    /// </param>
    /// <param name="connectionId">
    /// The id of the connection, as the hub gives it to the client.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the connection is out of the group.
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
    Task RemoveConnectionFromGroupAsync(string groupName, string connectionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveConnectionFromAllGroupsAsync"/> operation removes one connection from every group it is
    /// in.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection, as the hub gives it to the client.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the connection is in no group.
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
    Task RemoveConnectionFromAllGroupsAsync(string connectionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetGroupConnectionIdsAsync"/> operation lists the ids of the connections in a group, page by
    /// page as they are read.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group. It is case-sensitive and has at most 1024 characters.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of connection ids. Empty when the group has none.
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
    IAsyncEnumerable<string> GetGroupConnectionIdsAsync(string groupName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GroupExistsAsync"/> operation checks whether a group has at least one connection.
    /// </summary>
    /// <param name="groupName">
    /// The name of the group. It is case-sensitive and has at most 1024 characters.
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
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    Task<bool> GroupExistsAsync(string groupName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ConnectionExistsAsync"/> operation checks whether a connection is open.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection, as the hub gives it to the client.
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
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    Task<bool> ConnectionExistsAsync(string connectionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CloseConnectionAsync"/> operation closes a connection, such as one whose user signed out.
    /// </summary>
    /// <param name="connectionId">
    /// The id of the connection, as the hub gives it to the client.
    /// </param>
    /// <param name="reason">
    /// Optional. Why it was closed. The client receives it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the service has closed the connection.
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
    Task CloseConnectionAsync(string connectionId, string? reason = null, CancellationToken cancellationToken = default);
}
