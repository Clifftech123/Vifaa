namespace Vifaa.Queues;

/// <summary>
/// Everyday work with Azure Queue Storage: queues, and sending, receiving, updating and deleting messages.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa(...).AddQueueStorage()</c> and inject this interface.</para>
/// <para>Failed requests to Azure throw <see cref="AzureStorageException"/>, which carries the HTTP status and the Azure error code.</para>
/// <para>See <see href="https://learn.microsoft.com/azure/storage/queues/storage-queues-introduction">Introduction to Azure Queue Storage</see>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/queues.md">the Vifaa Queues guide</see>.</para>
/// </remarks>
public interface IQueueStorageClient {
    /// <summary>
    /// The <see cref="GetQueuesAsync"/> operation returns an async sequence of the names of the queues in the
    /// storage account. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the queue names, fetched from Azure page by page as you read
    /// them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    IAsyncEnumerable<string> GetQueuesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateQueueIfNotExistsAsync"/> operation creates a queue, if it does not already exist.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the queue was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task<bool> CreateQueueIfNotExistsAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteQueueAsync"/> operation deletes a queue and every message in it, if the queue
    /// exists. Azure can take a while to finish. Until then, a queue with the same name cannot be created.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the queue was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task<bool> DeleteQueueAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="QueueExistsAsync"/> operation checks whether a queue exists in the storage account.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the queue exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task<bool> QueueExistsAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetApproximateMessageCountAsync"/> operation returns roughly how many messages a queue
    /// holds. Azure does not promise an exact number. It includes messages that are hidden for now.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="int"/> with the approximate number of messages.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task<int> GetApproximateMessageCountAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendMessageAsync(string, string, TimeSpan?, TimeSpan?, CancellationToken)"/> operation
    /// adds a text message to a queue. A message can be up to 64 KiB.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="messageText">
    /// The text of the message.
    /// </param>
    /// <param name="visibilityTimeout">
    /// Optional. How long until the message can be received. It can be received at once when this is not set.
    /// </param>
    /// <param name="timeToLive">
    /// Optional. How long the message is kept. The default is 7 days.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueMessageReceipt"/> that can be used to update or delete the message.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueMessageReceipt> SendMessageAsync(string queueName, string messageText, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendMessageAsync(string, byte[], TimeSpan?, TimeSpan?, CancellationToken)"/> operation
    /// adds binary content to a queue. The bytes are stored as Base64 text, which counts towards the 64 KiB
    /// limit. Read them back with <see cref="QueueMessageDetails.GetBytes"/>.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="content">
    /// The bytes to send.
    /// </param>
    /// <param name="visibilityTimeout">
    /// Optional. How long until the message can be received. It can be received at once when this is not set.
    /// </param>
    /// <param name="timeToLive">
    /// Optional. How long the message is kept. The default is 7 days.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueMessageReceipt"/> that can be used to update or delete the message.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueMessageReceipt> SendMessageAsync(string queueName, byte[] content, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendMessagesAsync"/> operation adds several text messages to a queue, one at a time. The
    /// work stops at the first failure. Messages sent before it stay in the queue, and the exception says how
    /// many there were.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="messageTexts">
    /// The texts of the messages.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of <see cref="QueueMessageReceipt"/> values, one for each message, in order.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<QueueMessageReceipt>> SendMessagesAsync(string queueName, IEnumerable<string> messageTexts, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReceiveMessagesAsync"/> operation takes messages from the front of a queue and hides them
    /// from other receivers. Delete each message once you have handled it. If you do not, it can be received
    /// again when the visibility timeout ends.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="maxMessages">
    /// The most messages to return, from 1 to 32. The default is 1.
    /// </param>
    /// <param name="visibilityTimeout">
    /// Optional. How long the messages stay hidden. The default is 30 seconds.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the messages, which is empty when none can be received.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxMessages"/> is not between 1 and 32.
    /// </exception>
    Task<IReadOnlyList<QueueMessageDetails>> ReceiveMessagesAsync(string queueName, int maxMessages = 1, TimeSpan? visibilityTimeout = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PeekMessagesAsync"/> operation reads messages at the front of a queue without hiding
    /// them. Peeked messages have no pop receipt, so they cannot be updated or deleted.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="maxMessages">
    /// The most messages to return, from 1 to 32. The default is 1.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the messages, which is empty when there are none.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxMessages"/> is not between 1 and 32.
    /// </exception>
    Task<IReadOnlyList<QueueMessageDetails>> PeekMessagesAsync(string queueName, int maxMessages = 1, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteMessageAsync"/> operation removes a message that you received.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="messageId">
    /// The <see cref="QueueMessageDetails.MessageId"/> of the message.
    /// </param>
    /// <param name="popReceipt">
    /// The <see cref="QueueMessageDetails.PopReceipt"/> returned when the message was received, or by the last update.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or receipt is <c>null</c>, empty or not valid.
    /// </exception>
    Task DeleteMessageAsync(string queueName, string messageId, string popReceipt, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateMessageAsync"/> operation replaces the text of a received message and sets how long
    /// it stays hidden. Use it to keep a message hidden while long work continues. The old pop receipt stops
    /// working.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="messageId">
    /// The <see cref="QueueMessageDetails.MessageId"/> of the message.
    /// </param>
    /// <param name="popReceipt">
    /// The <see cref="QueueMessageDetails.PopReceipt"/> returned when the message was received, or by the last update.
    /// </param>
    /// <param name="messageText">
    /// The new text of the message.
    /// </param>
    /// <param name="visibilityTimeout">
    /// How long the message stays hidden from now.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueMessageReceipt"/> with the new pop receipt.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or receipt is <c>null</c>, empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueMessageReceipt> UpdateMessageAsync(string queueName, string messageId, string popReceipt, string messageText, TimeSpan visibilityTimeout, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ClearMessagesAsync"/> operation deletes every message in a queue. This cannot be undone.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task ClearMessagesAsync(string queueName, CancellationToken cancellationToken = default);
}
