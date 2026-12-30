namespace Vifaa.ServiceBus;

/// <summary>Sends messages with Azure Service Bus, and receives and settles them from queues and subscriptions.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddServiceBusMessaging(...)</c> and inject this interface.</para>
/// <para>Queues and subscriptions that require sessions are not supported.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/servicebus.md">the Vifaa Service Bus guide</see>.</para>
/// </remarks>
public interface IServiceBusMessagingClient : IAsyncDisposable, IDisposable {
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
    Task SendMessageAsync(string queueOrTopicName, ServiceBusOutgoingMessage message, CancellationToken cancellationToken = default);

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
    Task SendMessagesAsync(string queueOrTopicName, IEnumerable<ServiceBusOutgoingMessage> messages, CancellationToken cancellationToken = default);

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
    Task<IReadOnlyList<ServiceBusDelivery>> ReceiveMessagesAsync(string queueName, int maxMessages = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default);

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
    Task<IReadOnlyList<ServiceBusDelivery>> ReceiveSubscriptionMessagesAsync(string topicName, string subscriptionName, int maxMessages = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CompleteMessageAsync"/> operation removes a message that you have handled.
    /// </summary>
    /// <param name="delivery">
    /// The delivery returned when the message was received by this client.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task CompleteMessageAsync(ServiceBusDelivery delivery, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AbandonMessageAsync"/> operation releases the lock, so that the message is delivered
    /// again.
    /// </summary>
    /// <param name="delivery">
    /// The delivery returned when the message was received by this client.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task AbandonMessageAsync(ServiceBusDelivery delivery, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeadLetterMessageAsync"/> operation moves a message that cannot be handled to the
    /// dead-letter queue.
    /// </summary>
    /// <param name="delivery">
    /// The delivery returned when the message was received by this client.
    /// </param>
    /// <param name="reason">
    /// Optional. A short reason, kept with the message.
    /// </param>
    /// <param name="description">
    /// Optional. More detail, kept with the message.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task DeadLetterMessageAsync(ServiceBusDelivery delivery, string? reason = null, string? description = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenewMessageLockAsync"/> operation extends the lock while long work continues.
    /// </summary>
    /// <param name="delivery">
    /// The delivery returned when the message was received by this client.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenewMessageLockAsync(ServiceBusDelivery delivery, CancellationToken cancellationToken = default);
}
