namespace Vifaa.ServiceBus;

public partial class ServiceBusMessagingClient {
    /// <summary>
    /// The <see cref="SendMessageAsync"/> operation sends one message to a queue or topic.
    /// </summary>
    /// <param name="queueOrTopicName">
    /// The name of the queue or topic.
    /// </param>
    /// <param name="message">
    /// The message to send.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task SendMessageAsync(string queueOrTopicName, ServiceBusOutgoingMessage message, CancellationToken cancellationToken = default) {
        var sender = GetSender(queueOrTopicName);
        if (message == null) throw new ArgumentNullException(nameof(message));
        var outgoing = ServiceBusMessageMapper.ToServiceBusMessage(message);
        await ServiceBusRequestExecutor.ExecuteAsync(
            () => sender.SendMessageAsync(outgoing, cancellationToken),
            $"Failed to send a message to '{queueOrTopicName}'.").ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="SendMessagesAsync"/> operation sends several messages in one request: all of them are
    /// accepted, or none. Together they must fit the size limit of one batch.
    /// </summary>
    /// <param name="queueOrTopicName">
    /// The name of the queue or topic.
    /// </param>
    /// <param name="messages">
    /// The messages to send.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task SendMessagesAsync(string queueOrTopicName, IEnumerable<ServiceBusOutgoingMessage> messages, CancellationToken cancellationToken = default) {
        var sender = GetSender(queueOrTopicName);
        if (messages == null) throw new ArgumentNullException(nameof(messages));
        var outgoing = messages
            .Select(message => ServiceBusMessageMapper.ToServiceBusMessage(
                message ?? throw new ArgumentException("A message is null.", nameof(messages))))
            .ToList();
        if (outgoing.Count == 0) return;

        await ServiceBusRequestExecutor.ExecuteAsync(
            () => sender.SendMessagesAsync(outgoing, cancellationToken),
            $"Failed to send messages to '{queueOrTopicName}'.").ConfigureAwait(false);
    }
}
