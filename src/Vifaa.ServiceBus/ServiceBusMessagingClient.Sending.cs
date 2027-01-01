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
    /// The <see cref="SendMessagesAsync"/> operation sends several messages, in order, in as few batches as their
    /// size allows. The messages of one batch are accepted together or not at all. When a later batch fails, the
    /// earlier ones stay sent.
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

        var failure = $"Failed to send messages to '{queueOrTopicName}'.";
        // A batch is limited in size, so the messages go out in as many batches as they need, in order.
        var next = 0;
        while (next < outgoing.Count) {
            using var batch = await ServiceBusRequestExecutor.ExecuteAsync(
                async () => await sender.CreateMessageBatchAsync(cancellationToken).ConfigureAwait(false), failure).ConfigureAwait(false);
            while (next < outgoing.Count && batch.TryAddMessage(outgoing[next])) next++;
            if (batch.Count == 0)
                throw new ArgumentException($"Message {next} is larger than a batch can hold ({batch.MaxSizeInBytes} bytes).", nameof(messages));
            await ServiceBusRequestExecutor.ExecuteAsync(() => sender.SendMessagesAsync(batch, cancellationToken), failure).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public async Task<long> ScheduleMessageAsync(string queueOrTopicName, ServiceBusOutgoingMessage message, DateTimeOffset enqueueOn, CancellationToken cancellationToken = default) {
        var sender = GetSender(queueOrTopicName);
        if (message == null) throw new ArgumentNullException(nameof(message));
        var outgoing = ServiceBusMessageMapper.ToServiceBusMessage(message);
        return await ServiceBusRequestExecutor.ExecuteAsync(
            () => sender.ScheduleMessageAsync(outgoing, enqueueOn, cancellationToken),
            $"Failed to schedule a message for '{queueOrTopicName}'.").ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<long>> ScheduleMessagesAsync(string queueOrTopicName, IEnumerable<ServiceBusOutgoingMessage> messages, DateTimeOffset enqueueOn, CancellationToken cancellationToken = default) {
        var sender = GetSender(queueOrTopicName);
        if (messages == null) throw new ArgumentNullException(nameof(messages));
        var outgoing = messages
            .Select(message => ServiceBusMessageMapper.ToServiceBusMessage(
                message ?? throw new ArgumentException("A message is null.", nameof(messages))))
            .ToList();
        if (outgoing.Count == 0) return [];
        return await ServiceBusRequestExecutor.ExecuteAsync(
            () => sender.ScheduleMessagesAsync(outgoing, enqueueOn, cancellationToken),
            $"Failed to schedule messages for '{queueOrTopicName}'.").ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task CancelScheduledMessageAsync(string queueOrTopicName, long sequenceNumber, CancellationToken cancellationToken = default) {
        var sender = GetSender(queueOrTopicName);
        await ServiceBusRequestExecutor.ExecuteAsync(
            () => sender.CancelScheduledMessageAsync(sequenceNumber, cancellationToken),
            $"Failed to cancel scheduled message {sequenceNumber} of '{queueOrTopicName}'.").ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task CancelScheduledMessagesAsync(string queueOrTopicName, IEnumerable<long> sequenceNumbers, CancellationToken cancellationToken = default) {
        var sender = GetSender(queueOrTopicName);
        if (sequenceNumbers == null) throw new ArgumentNullException(nameof(sequenceNumbers));
        var numbers = sequenceNumbers.ToList();
        if (numbers.Count == 0) return;
        await ServiceBusRequestExecutor.ExecuteAsync(
            () => sender.CancelScheduledMessagesAsync(numbers, cancellationToken),
            $"Failed to cancel scheduled messages of '{queueOrTopicName}'.").ConfigureAwait(false);
    }
}
