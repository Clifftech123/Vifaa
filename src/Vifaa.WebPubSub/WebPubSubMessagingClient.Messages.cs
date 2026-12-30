using Azure;
using Azure.Core;

namespace Vifaa.WebPubSub;

public partial class WebPubSubMessagingClient {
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
    public Task SendToAllAsync(WebPubSubOutgoingMessage message, IEnumerable<string>? excludedConnectionIds = null, CancellationToken cancellationToken = default) {
        if (message == null) throw new ArgumentNullException(nameof(message));
        var excluded = Excluded(excludedConnectionIds);
        return ChangeAsync(context => _serviceClient.SendToAllAsync(RequestContent.Create(message.Body),
                new ContentType(message.ContentType), excluded: excluded, filter: null, context: context),
            "Failed to send a message to all connections.", cancellationToken);
    }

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
    public Task SendToGroupAsync(string groupName, WebPubSubOutgoingMessage message, IEnumerable<string>? excludedConnectionIds = null, CancellationToken cancellationToken = default) {
        WebPubSubNames.Group(groupName, nameof(groupName));
        if (message == null) throw new ArgumentNullException(nameof(message));
        var excluded = Excluded(excludedConnectionIds);
        return ChangeAsync(context => _serviceClient.SendToGroupAsync(groupName, RequestContent.Create(message.Body),
                new ContentType(message.ContentType), excluded: excluded, filter: null, context: context),
            $"Failed to send a message to group '{groupName}'.", cancellationToken);
    }

    private static List<string>? Excluded(IEnumerable<string>? connectionIds) =>
        connectionIds == null ? null : WebPubSubNames.All(connectionIds, Guard.NotBlank, "excludedConnectionIds");

    private Task ChangeAsync(Func<RequestContext, Task<Response>> request, string failureMessage, CancellationToken cancellationToken) =>
        WebPubSubRequestExecutor.ExecuteAsync(
            () => request(new RequestContext { CancellationToken = cancellationToken }), failureMessage, cancellationToken);
}
