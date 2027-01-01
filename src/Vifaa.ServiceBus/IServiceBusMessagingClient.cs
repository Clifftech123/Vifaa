namespace Vifaa.ServiceBus;

/// <summary>
/// Sends, schedules, receives and settles messages with Azure Service Bus, in queues, subscriptions, sessions and
/// dead-letter queues, one call at a time or continuously in the background.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddServiceBusMessaging(...)</c> and inject this interface.</para>
/// <para>To create and change queues, topics, subscriptions and rules, use <see cref="IServiceBusManagementClient"/>.</para>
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

    // Scheduling

    /// <summary>
    /// The <see cref="ScheduleMessageAsync"/> operation sends a message that becomes visible to receivers only at a
    /// given time.
    /// </summary>
    /// <param name="queueOrTopicName">
    /// The name of the queue or topic.
    /// </param>
    /// <param name="message">
    /// The message to send.
    /// </param>
    /// <param name="enqueueOn">
    /// When the message becomes visible to receivers.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="long"/> with the sequence number of the message, to cancel it with
    /// <see cref="CancelScheduledMessageAsync"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<long> ScheduleMessageAsync(string queueOrTopicName, ServiceBusOutgoingMessage message, DateTimeOffset enqueueOn, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ScheduleMessagesAsync"/> operation sends messages that become visible to receivers only at a
    /// given time.
    /// </summary>
    /// <param name="queueOrTopicName">
    /// The name of the queue or topic.
    /// </param>
    /// <param name="messages">
    /// The messages to send.
    /// </param>
    /// <param name="enqueueOn">
    /// When the messages become visible to receivers.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of the sequence numbers of the messages, in the same order.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<long>> ScheduleMessagesAsync(string queueOrTopicName, IEnumerable<ServiceBusOutgoingMessage> messages, DateTimeOffset enqueueOn, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CancelScheduledMessageAsync"/> operation cancels a scheduled message before it becomes
    /// visible. Cancelling one that was already delivered or cancelled does nothing.
    /// </summary>
    /// <param name="queueOrTopicName">
    /// The name of the queue or topic.
    /// </param>
    /// <param name="sequenceNumber">
    /// The sequence number returned when the message was scheduled.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task CancelScheduledMessageAsync(string queueOrTopicName, long sequenceNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CancelScheduledMessagesAsync"/> operation cancels scheduled messages before they become
    /// visible.
    /// </summary>
    /// <param name="queueOrTopicName">
    /// The name of the queue or topic.
    /// </param>
    /// <param name="sequenceNumbers">
    /// The sequence numbers returned when the messages were scheduled.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task CancelScheduledMessagesAsync(string queueOrTopicName, IEnumerable<long> sequenceNumbers, CancellationToken cancellationToken = default);

    // Peeking

    /// <summary>
    /// The <see cref="PeekMessagesAsync"/> operation reads messages of a queue without locking or removing them,
    /// for example to inspect a backlog.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="maxMessages">
    /// The most messages to return. The default is 1.
    /// </param>
    /// <param name="fromSequenceNumber">
    /// Optional. The sequence number to start from. <c>null</c>, the default, continues after the last message
    /// peeked by this client, starting with the oldest.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="ServiceBusDelivery"/>, empty when there are no more. They
    /// cannot be settled.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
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
    Task<IReadOnlyList<ServiceBusDelivery>> PeekMessagesAsync(string queueName, int maxMessages = 1, long? fromSequenceNumber = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PeekSubscriptionMessagesAsync"/> operation reads messages of a topic subscription without
    /// locking or removing them.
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
    /// <param name="fromSequenceNumber">
    /// Optional. The sequence number to start from. <c>null</c>, the default, continues after the last message
    /// peeked by this client, starting with the oldest.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="ServiceBusDelivery"/>, empty when there are no more. They
    /// cannot be settled.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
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
    Task<IReadOnlyList<ServiceBusDelivery>> PeekSubscriptionMessagesAsync(string topicName, string subscriptionName, int maxMessages = 1, long? fromSequenceNumber = null, CancellationToken cancellationToken = default);

    // Deferral

    /// <summary>
    /// The <see cref="DeferMessageAsync"/> operation sets a message aside. It stays in the queue or subscription
    /// but is only delivered when asked for by its sequence number, with
    /// <see cref="ReceiveDeferredMessagesAsync"/>.
    /// </summary>
    /// <param name="delivery">
    /// A delivery returned by a receive operation or passed to a message handler. Keep its
    /// <see cref="ServiceBusDelivery.SequenceNumber"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task DeferMessageAsync(ServiceBusDelivery delivery, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReceiveDeferredMessagesAsync"/> operation receives deferred messages of a queue by their
    /// sequence numbers. Settle each one.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="sequenceNumbers">
    /// The sequence numbers of the messages.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="ServiceBusDelivery"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<ServiceBusDelivery>> ReceiveDeferredMessagesAsync(string queueName, IEnumerable<long> sequenceNumbers, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReceiveDeferredSubscriptionMessagesAsync"/> operation receives deferred messages of a topic
    /// subscription by their sequence numbers. Settle each one.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="sequenceNumbers">
    /// The sequence numbers of the messages.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="ServiceBusDelivery"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<ServiceBusDelivery>> ReceiveDeferredSubscriptionMessagesAsync(string topicName, string subscriptionName, IEnumerable<long> sequenceNumbers, CancellationToken cancellationToken = default);

    // Dead-letter queues

    /// <summary>
    /// The <see cref="ReceiveDeadLetterMessagesAsync"/> operation receives messages from the dead-letter queue of a
    /// queue, to inspect or resend them. Complete each one to remove it.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="maxMessages">
    /// The most messages to return. The default is 1.
    /// </param>
    /// <param name="maxWaitTime">
    /// Optional. How long to wait for a first message. The Azure SDK default is used when this is <c>null</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="ServiceBusDelivery"/>, with
    /// <see cref="ServiceBusDelivery.DeadLetterReason"/> set. Empty when none arrived in time.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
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
    Task<IReadOnlyList<ServiceBusDelivery>> ReceiveDeadLetterMessagesAsync(string queueName, int maxMessages = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReceiveDeadLetterSubscriptionMessagesAsync"/> operation receives messages from the
    /// dead-letter queue of a topic subscription. Complete each one to remove it.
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
    /// Optional. How long to wait for a first message. The Azure SDK default is used when this is <c>null</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="ServiceBusDelivery"/>, with
    /// <see cref="ServiceBusDelivery.DeadLetterReason"/> set. Empty when none arrived in time.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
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
    Task<IReadOnlyList<ServiceBusDelivery>> ReceiveDeadLetterSubscriptionMessagesAsync(string topicName, string subscriptionName, int maxMessages = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default);

    // Sessions

    /// <summary>
    /// The <see cref="AcceptSessionAsync"/> operation takes a session of a queue that uses sessions, so that you
    /// alone receive its messages, in order. Dispose the session when you are done.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="sessionId">
    /// Optional. The session to take. <c>null</c>, the default, takes the next session that has messages and that
    /// no one else holds.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="ServiceBusSession"/> to receive from and store state with.
    /// </returns>
    /// <remarks>
    /// Without <paramref name="sessionId"/>, it waits until a session is free and throws with the code
    /// <c>ServiceTimeout</c> when none becomes free in time. An <see cref="AzureServiceException"/> will be thrown
    /// if a failure occurs. It carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<ServiceBusSession> AcceptSessionAsync(string queueName, string? sessionId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AcceptSubscriptionSessionAsync"/> operation takes a session of a topic subscription that uses
    /// sessions. Dispose the session when you are done.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="sessionId">
    /// Optional. The session to take. <c>null</c>, the default, takes the next session that has messages and that
    /// no one else holds.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="ServiceBusSession"/> to receive from and store state with.
    /// </returns>
    /// <remarks>
    /// Without <paramref name="sessionId"/>, it waits until a session is free and throws with the code
    /// <c>ServiceTimeout</c> when none becomes free in time. An <see cref="AzureServiceException"/> will be thrown
    /// if a failure occurs. It carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<ServiceBusSession> AcceptSubscriptionSessionAsync(string topicName, string subscriptionName, string? sessionId = null, CancellationToken cancellationToken = default);

    // Processing in the background

    /// <summary>
    /// The <see cref="ProcessMessagesAsync"/> operation receives the messages of a queue continuously and passes
    /// each one to <paramref name="messageHandler"/>, until <paramref name="cancellationToken"/> is cancelled.
    /// Locks are renewed while a handler runs.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="messageHandler">
    /// Handles one message. With the default options, the message is completed when the handler returns and
    /// abandoned when it throws. Its token is cancelled when processing stops.
    /// </param>
    /// <param name="errorHandler">
    /// Is told about failures, including exceptions thrown by <paramref name="messageHandler"/>, so that you can
    /// log them. Processing carries on.
    /// </param>
    /// <param name="options">
    /// Optional. Concurrency, completion and lock renewal settings. The defaults are used when this is <c>null
    ///</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancel this <see cref="CancellationToken"/> to stop. The operation then waits for the handlers that are
    /// still running and completes without an exception.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that runs for as long as messages are processed.
    /// </returns>
    /// <remarks>
    /// Messages are delivered at least once, so handling a message twice must be safe. After a message has been
    /// abandoned as many times as the queue allows (10 by default), Azure moves it to the dead-letter queue. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A setting of <paramref name="options"/> is out of range.
    /// </exception>
    Task ProcessMessagesAsync(string queueName, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler, Func<ServiceBusProcessingError, Task> errorHandler, ServiceBusProcessingOptions? options = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ProcessSubscriptionMessagesAsync"/> operation receives the messages of a topic subscription
    /// continuously and passes each one to <paramref name="messageHandler"/>, until
    /// <paramref name="cancellationToken"/> is cancelled.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="messageHandler">
    /// Handles one message. With the default options, the message is completed when the handler returns and
    /// abandoned when it throws. Its token is cancelled when processing stops.
    /// </param>
    /// <param name="errorHandler">
    /// Is told about failures, including exceptions thrown by <paramref name="messageHandler"/>, so that you can
    /// log them. Processing carries on.
    /// </param>
    /// <param name="options">
    /// Optional. Concurrency, completion and lock renewal settings. The defaults are used when this is <c>null
    ///</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancel this <see cref="CancellationToken"/> to stop. The operation then waits for the handlers that are
    /// still running and completes without an exception.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that runs for as long as messages are processed.
    /// </returns>
    /// <remarks>
    /// Messages are delivered at least once, so handling a message twice must be safe. After a message has been
    /// abandoned as many times as the queue allows (10 by default), Azure moves it to the dead-letter queue. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A setting of <paramref name="options"/> is out of range.
    /// </exception>
    Task ProcessSubscriptionMessagesAsync(string topicName, string subscriptionName, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler, Func<ServiceBusProcessingError, Task> errorHandler, ServiceBusProcessingOptions? options = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ProcessSessionMessagesAsync"/> operation processes a queue that uses sessions: several
    /// sessions at once, and the messages of each session in order.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="messageHandler">
    /// Handles one message. With the default options, the message is completed when the handler returns and
    /// abandoned when it throws. Its token is cancelled when processing stops.
    /// </param>
    /// <param name="errorHandler">
    /// Is told about failures, including exceptions thrown by <paramref name="messageHandler"/>, so that you can
    /// log them. Processing carries on.
    /// </param>
    /// <param name="options">
    /// Optional. Concurrency, completion and lock renewal settings. The defaults are used when this is <c>null
    ///</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancel this <see cref="CancellationToken"/> to stop. The operation then waits for the handlers that are
    /// still running and completes without an exception.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that runs for as long as messages are processed.
    /// </returns>
    /// <remarks>
    /// Messages are delivered at least once, so handling a message twice must be safe. After a message has been
    /// abandoned as many times as the queue allows (10 by default), Azure moves it to the dead-letter queue. To
    /// store session state, take a session with <see cref="AcceptSessionAsync"/> instead. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A setting of <paramref name="options"/> is out of range.
    /// </exception>
    Task ProcessSessionMessagesAsync(string queueName, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler, Func<ServiceBusProcessingError, Task> errorHandler, ServiceBusProcessingOptions? options = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ProcessSubscriptionSessionMessagesAsync"/> operation processes a topic subscription that uses
    /// sessions: several sessions at once, and the messages of each session in order.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="messageHandler">
    /// Handles one message. With the default options, the message is completed when the handler returns and
    /// abandoned when it throws. Its token is cancelled when processing stops.
    /// </param>
    /// <param name="errorHandler">
    /// Is told about failures, including exceptions thrown by <paramref name="messageHandler"/>, so that you can
    /// log them. Processing carries on.
    /// </param>
    /// <param name="options">
    /// Optional. Concurrency, completion and lock renewal settings. The defaults are used when this is <c>null
    ///</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancel this <see cref="CancellationToken"/> to stop. The operation then waits for the handlers that are
    /// still running and completes without an exception.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that runs for as long as messages are processed.
    /// </returns>
    /// <remarks>
    /// Messages are delivered at least once, so handling a message twice must be safe. After a message has been
    /// abandoned as many times as the queue allows (10 by default), Azure moves it to the dead-letter queue. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A setting of <paramref name="options"/> is out of range.
    /// </exception>
    Task ProcessSubscriptionSessionMessagesAsync(string topicName, string subscriptionName, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler, Func<ServiceBusProcessingError, Task> errorHandler, ServiceBusProcessingOptions? options = null, CancellationToken cancellationToken = default);
}
