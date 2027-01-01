namespace Vifaa.ServiceBus;

/// <summary>
/// Creates, reads, changes and deletes the queues, topics, subscriptions and rules of an Azure Service Bus
/// namespace, and reads their message counts.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddServiceBusManagement(...)</c> and inject this interface.</para>
/// <para>
/// It needs the <c>Manage</c> right, or the <c>Azure Service Bus Data Owner</c> role. To send and receive
/// messages, use <see cref="IServiceBusMessagingClient"/>.
/// </para>
/// <para>Settings use the Azure SDK types, such as <see cref="CreateQueueOptions"/> and <see cref="QueueProperties"/>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/servicebus.md">the Vifaa Service Bus guide</see>.</para>
/// </remarks>
public interface IServiceBusManagementClient {

    // Queues

    /// <summary>
    /// The <see cref="CreateQueueAsync"/> operation creates a queue with the settings in
    /// <paramref name="options"/>.
    /// </summary>
    /// <param name="options">
    /// The name and settings of the queue. Settings left unset take the Azure defaults.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueProperties"/> with the settings of the new queue.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityAlreadyExists</c> when a queue with the name exists. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueProperties> CreateQueueAsync(CreateQueueOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateQueueIfNotExistsAsync"/> operation creates a queue, if it does not already exist. An
    /// existing queue keeps its settings.
    /// </summary>
    /// <param name="options">
    /// The name and settings of the queue.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the queue was created; <c>false</c> if it already existed.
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
    Task<bool> CreateQueueIfNotExistsAsync(CreateQueueOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetQueueAsync"/> operation returns the settings of a queue.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueProperties> GetQueueAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetQueuesAsync"/> operation returns an async sequence of the queues in the namespace. Use
    /// <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="QueueProperties"/>, fetched from Azure page by page as
    /// you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    IAsyncEnumerable<QueueProperties> GetQueuesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateQueueAsync"/> operation changes the settings of a queue. Read it with
    /// <see cref="GetQueueAsync"/>, change the properties, then pass it here.
    /// </summary>
    /// <param name="queue">
    /// The queue with its changed settings. Some settings, such as whether it uses sessions, cannot change after
    /// creation.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueProperties"/> with the saved settings.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueProperties> UpdateQueueAsync(QueueProperties queue, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteQueueAsync"/> operation deletes a queue and the messages in it, if it exists.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the queue was deleted; <c>false</c> if it did not exist.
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
    Task<bool> DeleteQueueAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="QueueExistsAsync"/> operation checks whether a queue exists.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the queue exists; otherwise <c>false</c>.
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
    Task<bool> QueueExistsAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetQueueRuntimePropertiesAsync"/> operation returns the message counts and size of a queue,
    /// such as how many messages are active or dead-lettered.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueRuntimeProperties"/> with the counts.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueRuntimeProperties> GetQueueRuntimePropertiesAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetQueuesRuntimePropertiesAsync"/> operation returns an async sequence of the message counts
    /// of the queues in the namespace. Use <c>await foreach</c>. Errors are thrown while you read, not when you
    /// call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="QueueRuntimeProperties"/>, fetched from Azure page by
    /// page as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    IAsyncEnumerable<QueueRuntimeProperties> GetQueuesRuntimePropertiesAsync(CancellationToken cancellationToken = default);

    // Topics

    /// <summary>
    /// The <see cref="CreateTopicAsync"/> operation creates a topic with the settings in
    /// <paramref name="options"/>.
    /// </summary>
    /// <param name="options">
    /// The name and settings of the topic. Settings left unset take the Azure defaults.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TopicProperties"/> with the settings of the new topic.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityAlreadyExists</c> when a topic with the name exists. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<TopicProperties> CreateTopicAsync(CreateTopicOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateTopicIfNotExistsAsync"/> operation creates a topic, if it does not already exist. An
    /// existing topic keeps its settings.
    /// </summary>
    /// <param name="options">
    /// The name and settings of the topic.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the topic was created; <c>false</c> if it already existed.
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
    Task<bool> CreateTopicIfNotExistsAsync(CreateTopicOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetTopicAsync"/> operation returns the settings of a topic.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TopicProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<TopicProperties> GetTopicAsync(string topicName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetTopicsAsync"/> operation returns an async sequence of the topics in the namespace. Use
    /// <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="TopicProperties"/>, fetched from Azure page by page as
    /// you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    IAsyncEnumerable<TopicProperties> GetTopicsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateTopicAsync"/> operation changes the settings of a topic. Read it with
    /// <see cref="GetTopicAsync"/>, change the properties, then pass it here.
    /// </summary>
    /// <param name="topic">
    /// The topic with its changed settings. Some settings, such as whether it uses sessions, cannot change after
    /// creation.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TopicProperties"/> with the saved settings.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<TopicProperties> UpdateTopicAsync(TopicProperties topic, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteTopicAsync"/> operation deletes a topic and the messages in it, if it exists.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the topic was deleted; <c>false</c> if it did not exist.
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
    Task<bool> DeleteTopicAsync(string topicName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="TopicExistsAsync"/> operation checks whether a topic exists.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the topic exists; otherwise <c>false</c>.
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
    Task<bool> TopicExistsAsync(string topicName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetTopicRuntimePropertiesAsync"/> operation returns the message counts and size of a topic,
    /// such as how many messages are active or dead-lettered.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TopicRuntimeProperties"/> with the counts.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<TopicRuntimeProperties> GetTopicRuntimePropertiesAsync(string topicName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetTopicsRuntimePropertiesAsync"/> operation returns an async sequence of the message counts
    /// of the topics in the namespace. Use <c>await foreach</c>. Errors are thrown while you read, not when you
    /// call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="TopicRuntimeProperties"/>, fetched from Azure page by
    /// page as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    IAsyncEnumerable<TopicRuntimeProperties> GetTopicsRuntimePropertiesAsync(CancellationToken cancellationToken = default);

    // Subscriptions

    /// <summary>
    /// The <see cref="CreateSubscriptionAsync"/> operation creates a subscription with the settings in
    /// <paramref name="options"/>.
    /// </summary>
    /// <param name="options">
    /// The name and settings of the subscription, with the name of its topic. Settings left unset take the Azure
    /// defaults.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="SubscriptionProperties"/> with the settings of the new subscription.
    /// </returns>
    /// <remarks>
    /// A new subscription receives every message of the topic, through a rule named <c>$Default</c>. Add rules
    /// with <see cref="CreateRuleAsync"/> and delete <c>$Default</c> to receive only some. Azure answers with the
    /// code <c>MessagingEntityAlreadyExists</c> when a subscription with the name exists. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<SubscriptionProperties> CreateSubscriptionAsync(CreateSubscriptionOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateSubscriptionIfNotExistsAsync"/> operation creates a subscription, if it does not
    /// already exist. An existing subscription keeps its settings.
    /// </summary>
    /// <param name="options">
    /// The name and settings of the subscription.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the subscription was created; <c>false</c> if it already
    /// existed.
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
    Task<bool> CreateSubscriptionIfNotExistsAsync(CreateSubscriptionOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSubscriptionAsync"/> operation returns the settings of a subscription.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="SubscriptionProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<SubscriptionProperties> GetSubscriptionAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSubscriptionsAsync"/> operation returns an async sequence of the subscriptions of a topic.
    /// Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="SubscriptionProperties"/>, fetched from Azure page by
    /// page as you read them.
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
    IAsyncEnumerable<SubscriptionProperties> GetSubscriptionsAsync(string topicName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateSubscriptionAsync"/> operation changes the settings of a subscription. Read it with
    /// <see cref="GetSubscriptionAsync"/>, change the properties, then pass it here.
    /// </summary>
    /// <param name="subscription">
    /// The subscription with its changed settings. Some settings, such as whether it uses sessions, cannot change
    /// after creation.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="SubscriptionProperties"/> with the saved settings.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<SubscriptionProperties> UpdateSubscriptionAsync(SubscriptionProperties subscription, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteSubscriptionAsync"/> operation deletes a subscription and the messages in it, if it
    /// exists.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the subscription was deleted; <c>false</c> if it did not
    /// exist.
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
    Task<bool> DeleteSubscriptionAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SubscriptionExistsAsync"/> operation checks whether a subscription exists.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the subscription exists; otherwise <c>false</c>.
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
    Task<bool> SubscriptionExistsAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSubscriptionRuntimePropertiesAsync"/> operation returns the message counts and size of a
    /// subscription, such as how many messages are active or dead-lettered.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="SubscriptionRuntimeProperties"/> with the counts.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<SubscriptionRuntimeProperties> GetSubscriptionRuntimePropertiesAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSubscriptionsRuntimePropertiesAsync"/> operation returns an async sequence of the message
    /// counts of the subscriptions of a topic. Use <c>await foreach</c>. Errors are thrown while you read, not when
    /// you call.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="SubscriptionRuntimeProperties"/>, fetched from Azure page
    /// by page as you read them.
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
    IAsyncEnumerable<SubscriptionRuntimeProperties> GetSubscriptionsRuntimePropertiesAsync(string topicName, CancellationToken cancellationToken = default);

    // Rules

    /// <summary>
    /// The <see cref="CreateRuleAsync"/> operation creates a rule with the settings in <paramref name="options"/>.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="options">
    /// The name of the rule, its filter, such as a <see cref="SqlRuleFilter"/> or
    /// <see cref="CorrelationRuleFilter"/>, and an optional action.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="RuleProperties"/> with the settings of the new rule.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityAlreadyExists</c> when a rule with the name exists. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<RuleProperties> CreateRuleAsync(string topicName, string subscriptionName, CreateRuleOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateRuleIfNotExistsAsync"/> operation creates a rule, if it does not already exist. An
    /// existing rule keeps its settings.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="options">
    /// The name and settings of the rule.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the rule was created; <c>false</c> if it already existed.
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
    Task<bool> CreateRuleIfNotExistsAsync(string topicName, string subscriptionName, CreateRuleOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetRuleAsync"/> operation returns the settings of a rule.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="ruleName">
    /// The name of the rule.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="RuleProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<RuleProperties> GetRuleAsync(string topicName, string subscriptionName, string ruleName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetRulesAsync"/> operation returns an async sequence of the rules of a subscription. Use
    /// <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="RuleProperties"/>, fetched from Azure page by page as you
    /// read them.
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
    IAsyncEnumerable<RuleProperties> GetRulesAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateRuleAsync"/> operation changes the settings of a rule. Read it with
    /// <see cref="GetRuleAsync"/>, change the properties, then pass it here.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="rule">
    /// The rule with its changed settings. Some settings, such as whether it uses sessions, cannot change after
    /// creation.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="RuleProperties"/> with the saved settings.
    /// </returns>
    /// <remarks>
    /// Azure answers with the code <c>MessagingEntityNotFound</c> when it does not exist. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<RuleProperties> UpdateRuleAsync(string topicName, string subscriptionName, RuleProperties rule, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteRuleAsync"/> operation deletes a rule and the messages in it, if it exists.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="ruleName">
    /// The name of the rule.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the rule was deleted; <c>false</c> if it did not exist.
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
    Task<bool> DeleteRuleAsync(string topicName, string subscriptionName, string ruleName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RuleExistsAsync"/> operation checks whether a rule exists.
    /// </summary>
    /// <param name="topicName">
    /// The name of the topic.
    /// </param>
    /// <param name="subscriptionName">
    /// The name of the subscription.
    /// </param>
    /// <param name="ruleName">
    /// The name of the rule.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the rule exists; otherwise <c>false</c>.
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
    Task<bool> RuleExistsAsync(string topicName, string subscriptionName, string ruleName, CancellationToken cancellationToken = default);

    // Namespace

    /// <summary>
    /// The <see cref="GetNamespacePropertiesAsync"/> operation returns the name, tier and messaging units of the
    /// namespace.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="NamespaceProperties"/> for the namespace.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    Task<NamespaceProperties> GetNamespacePropertiesAsync(CancellationToken cancellationToken = default);
}
