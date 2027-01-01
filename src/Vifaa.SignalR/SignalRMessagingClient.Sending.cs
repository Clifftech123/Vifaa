using Microsoft.AspNetCore.SignalR;

namespace Vifaa.SignalR;

public partial class SignalRMessagingClient {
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
    public Task SendToUserAsync(string userId, string methodName, object? message, CancellationToken cancellationToken = default) {
        SignalRNames.RequireUserId(userId);
        Guard.NotBlank(methodName, nameof(methodName));
        return SendAsync(hub => hub.Clients.User(userId), methodName, message,
            $"Failed to send '{methodName}' to a user.", cancellationToken);
    }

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
    public Task SendToUsersAsync(IEnumerable<string> userIds, string methodName, object? message, CancellationToken cancellationToken = default) {
        var all = SignalRNames.RequireAll(userIds, id => SignalRNames.RequireUserId(id, nameof(userIds)), nameof(userIds));
        Guard.NotBlank(methodName, nameof(methodName));
        return SendToEachAsync(all, userId => SendAsync(hub => hub.Clients.User(userId), methodName, message,
            $"Failed to send '{methodName}' to a user.", cancellationToken));
    }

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
    public Task SendToGroupAsync(string groupName, string methodName, object? message, IEnumerable<string>? excludedConnectionIds = null, CancellationToken cancellationToken = default) {
        SignalRNames.RequireGroupName(groupName);
        Guard.NotBlank(methodName, nameof(methodName));
        var excluded = SignalRNames.OptionalConnectionIds(excludedConnectionIds, nameof(excludedConnectionIds));
        return SendAsync(hub => excluded == null ? hub.Clients.Group(groupName) : hub.Clients.GroupExcept(groupName, excluded), methodName, message,
            $"Failed to send '{methodName}' to group '{groupName}'.", cancellationToken);
    }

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
    public Task SendToGroupsAsync(IEnumerable<string> groupNames, string methodName, object? message, CancellationToken cancellationToken = default) {
        var all = SignalRNames.RequireAll(groupNames, name => SignalRNames.RequireGroupName(name, nameof(groupNames)), nameof(groupNames));
        Guard.NotBlank(methodName, nameof(methodName));
        return SendToEachAsync(all, groupName => SendAsync(hub => hub.Clients.Group(groupName), methodName, message,
            $"Failed to send '{methodName}' to group '{groupName}'.", cancellationToken));
    }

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
    public Task SendToAllAsync(string methodName, object? message, IEnumerable<string>? excludedConnectionIds = null, CancellationToken cancellationToken = default) {
        Guard.NotBlank(methodName, nameof(methodName));
        var excluded = SignalRNames.OptionalConnectionIds(excludedConnectionIds, nameof(excludedConnectionIds));
        return SendAsync(hub => excluded == null ? hub.Clients.All : hub.Clients.AllExcept(excluded), methodName, message,
            $"Failed to send '{methodName}' to all connections.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task SendToConnectionAsync(string connectionId, string methodName, object? message, CancellationToken cancellationToken = default) {
        SignalRNames.RequireConnectionId(connectionId);
        Guard.NotBlank(methodName, nameof(methodName));
        return SendAsync(hub => hub.Clients.Client(connectionId), methodName, message,
            $"Failed to send '{methodName}' to a connection.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task SendToConnectionsAsync(IEnumerable<string> connectionIds, string methodName, object? message, CancellationToken cancellationToken = default) {
        var all = SignalRNames.RequireAll(connectionIds, id => SignalRNames.RequireConnectionId(id, nameof(connectionIds)), nameof(connectionIds));
        Guard.NotBlank(methodName, nameof(methodName));
        // The service takes a list of connections in one request.
        return all.Length == 0 ? Task.CompletedTask : SendAsync(hub => hub.Clients.Clients(all), methodName, message,
            $"Failed to send '{methodName}' to connections.", cancellationToken);
    }

    // A large list must not open hundreds of requests at once. Every target is tried, and a failure is reported.
    private static async Task SendToEachAsync(IEnumerable<string> targets, Func<string, Task> send) {
        using var limit = new SemaphoreSlim(MaxRequestsAtOnce);
        await Task.WhenAll(targets.Select(async target => {
            await limit.WaitAsync().ConfigureAwait(false);
            try {
                await send(target).ConfigureAwait(false);
            }
            finally {
                limit.Release();
            }
        })).ConfigureAwait(false);
    }

    private const int MaxRequestsAtOnce = 20;

    private Task SendAsync(Func<ServiceHubContext, IClientProxy> target, string methodName, object? message,
        string failureMessage, CancellationToken cancellationToken) =>
        UseHubAsync(hub => target(hub).SendCoreAsync(methodName, new[] { message }, cancellationToken),
            failureMessage, cancellationToken);
}
