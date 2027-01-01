namespace Vifaa.ServiceBus;

public partial class ServiceBusMessagingClient {
    /// <summary>
    /// The <see cref="ReceiveMessagesAsync"/> operation receives messages from a queue. Each message is locked
    /// for you: complete, abandon or dead-letter it before the lock ends.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="maxMessages">
    /// The most messages to return. The default is 1.
    /// </param>
    /// <param name="maxWaitTime">
    /// Optional. How long to wait for a first message. The Azure SDK waits up to a minute when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the deliveries, which is empty when no message arrived in time.
    /// </returns>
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxMessages"/> is less than 1.
    /// </exception>
    public async Task<IReadOnlyList<ServiceBusDelivery>> ReceiveMessagesAsync(string queueName, int maxMessages = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default) {
        var receiver = GetQueueReceiver(queueName);
        if (maxMessages < 1) throw new ArgumentOutOfRangeException(nameof(maxMessages), "Ask for at least one message.");
        var messages = await ServiceBusRequestExecutor.ExecuteAsync(
            () => receiver.ReceiveMessagesAsync(maxMessages, maxWaitTime, cancellationToken),
            $"Failed to receive messages from '{receiver.EntityPath}'.").ConfigureAwait(false);
        return messages.Select(message => ServiceBusDeliveryMapper.ToServiceBusDelivery(message, receiver)).ToList();
    }

    /// <summary>
    /// The <see cref="ReceiveSubscriptionMessagesAsync"/> operation receives messages from a subscription of a
    /// topic. Each message is locked for you: complete, abandon or dead-letter it before the lock ends.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="maxMessages">
    /// The most messages to return. The default is 1.
    /// </param>
    /// <param name="maxWaitTime">
    /// Optional. How long to wait for a first message. The Azure SDK waits up to a minute when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the deliveries, which is empty when no message arrived in time.
    /// </returns>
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxMessages"/> is less than 1.
    /// </exception>
    public async Task<IReadOnlyList<ServiceBusDelivery>> ReceiveSubscriptionMessagesAsync(string topicName, string subscriptionName, int maxMessages = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default) {
        var receiver = GetSubscriptionReceiver(topicName, subscriptionName);
        if (maxMessages < 1) throw new ArgumentOutOfRangeException(nameof(maxMessages), "Ask for at least one message.");
        var messages = await ServiceBusRequestExecutor.ExecuteAsync(
            () => receiver.ReceiveMessagesAsync(maxMessages, maxWaitTime, cancellationToken),
            $"Failed to receive messages from '{receiver.EntityPath}'.").ConfigureAwait(false);
        return messages.Select(message => ServiceBusDeliveryMapper.ToServiceBusDelivery(message, receiver)).ToList();
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ServiceBusDelivery>> ReceiveDeadLetterMessagesAsync(string queueName, int maxMessages = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default) =>
        ReceiveAsync(GetDeadLetterReceiver(queueName), maxMessages, maxWaitTime, cancellationToken);

    /// <inheritdoc/>
    public Task<IReadOnlyList<ServiceBusDelivery>> ReceiveDeadLetterSubscriptionMessagesAsync(string topicName, string subscriptionName, int maxMessages = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default) =>
        ReceiveAsync(GetSubscriptionDeadLetterReceiver(topicName, subscriptionName), maxMessages, maxWaitTime, cancellationToken);

    /// <inheritdoc/>
    public Task<IReadOnlyList<ServiceBusDelivery>> PeekMessagesAsync(string queueName, int maxMessages = 1, long? fromSequenceNumber = null, CancellationToken cancellationToken = default) =>
        PeekAsync(GetQueueReceiver(queueName), maxMessages, fromSequenceNumber, cancellationToken);

    /// <inheritdoc/>
    public Task<IReadOnlyList<ServiceBusDelivery>> PeekSubscriptionMessagesAsync(string topicName, string subscriptionName, int maxMessages = 1, long? fromSequenceNumber = null, CancellationToken cancellationToken = default) =>
        PeekAsync(GetSubscriptionReceiver(topicName, subscriptionName), maxMessages, fromSequenceNumber, cancellationToken);

    /// <inheritdoc/>
    public Task<IReadOnlyList<ServiceBusDelivery>> ReceiveDeferredMessagesAsync(string queueName, IEnumerable<long> sequenceNumbers, CancellationToken cancellationToken = default) =>
        ReceiveDeferredAsync(GetQueueReceiver(queueName), sequenceNumbers, cancellationToken);

    /// <inheritdoc/>
    public Task<IReadOnlyList<ServiceBusDelivery>> ReceiveDeferredSubscriptionMessagesAsync(string topicName, string subscriptionName, IEnumerable<long> sequenceNumbers, CancellationToken cancellationToken = default) =>
        ReceiveDeferredAsync(GetSubscriptionReceiver(topicName, subscriptionName), sequenceNumbers, cancellationToken);

    private static async Task<IReadOnlyList<ServiceBusDelivery>> ReceiveAsync(ServiceBusReceiver receiver, int maxMessages, TimeSpan? maxWaitTime, CancellationToken cancellationToken) {
        if (maxMessages < 1) throw new ArgumentOutOfRangeException(nameof(maxMessages), "Ask for at least one message.");
        var messages = await ServiceBusRequestExecutor.ExecuteAsync(
            () => receiver.ReceiveMessagesAsync(maxMessages, maxWaitTime, cancellationToken),
            $"Failed to receive messages from '{receiver.EntityPath}'.").ConfigureAwait(false);
        return messages.Select(message => ServiceBusDeliveryMapper.ToServiceBusDelivery(message, receiver)).ToList();
    }

    // Peeked messages are not locked, so they cannot be settled.
    private static async Task<IReadOnlyList<ServiceBusDelivery>> PeekAsync(ServiceBusReceiver receiver, int maxMessages, long? fromSequenceNumber, CancellationToken cancellationToken) {
        if (maxMessages < 1) throw new ArgumentOutOfRangeException(nameof(maxMessages), "Ask for at least one message.");
        var messages = await ServiceBusRequestExecutor.ExecuteAsync(
            () => receiver.PeekMessagesAsync(maxMessages, fromSequenceNumber, cancellationToken),
            $"Failed to peek at messages of '{receiver.EntityPath}'.").ConfigureAwait(false);
        return messages.Select(message => new ServiceBusDelivery(message, null)).ToList();
    }

    private static async Task<IReadOnlyList<ServiceBusDelivery>> ReceiveDeferredAsync(ServiceBusReceiver receiver, IEnumerable<long> sequenceNumbers, CancellationToken cancellationToken) {
        if (sequenceNumbers == null) throw new ArgumentNullException(nameof(sequenceNumbers));
        var numbers = sequenceNumbers.ToList();
        if (numbers.Count == 0) return [];
        var messages = await ServiceBusRequestExecutor.ExecuteAsync(
            () => receiver.ReceiveDeferredMessagesAsync(numbers, cancellationToken),
            $"Failed to receive deferred messages from '{receiver.EntityPath}'.").ConfigureAwait(false);
        return messages.Select(message => ServiceBusDeliveryMapper.ToServiceBusDelivery(message, receiver)).ToList();
    }
}
