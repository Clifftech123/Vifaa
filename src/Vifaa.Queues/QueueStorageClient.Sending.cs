namespace Vifaa.Queues;

public partial class QueueStorageClient {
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
    public async Task<QueueMessageReceipt> SendMessageAsync(string queueName, string messageText, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        if (messageText == null) throw new ArgumentNullException(nameof(messageText));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.SendMessageAsync(messageText, visibilityTimeout, timeToLive, cancellationToken),
            $"Failed to send a message to queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
        return new QueueMessageReceipt {
            MessageId = response.Value.MessageId,
            PopReceipt = response.Value.PopReceipt,
            NextVisibleOn = response.Value.TimeNextVisible
        };
    }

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
    public Task<QueueMessageReceipt> SendMessageAsync(string queueName, byte[] content, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default) {
        if (content == null) throw new ArgumentNullException(nameof(content));
        return SendMessageAsync(queueName, Convert.ToBase64String(content), visibilityTimeout, timeToLive, cancellationToken);
    }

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
    public async Task<IReadOnlyList<QueueMessageReceipt>> SendMessagesAsync(string queueName, IEnumerable<string> messageTexts, CancellationToken cancellationToken = default) {
        Guard.ResourceName(queueName, nameof(queueName));
        if (messageTexts == null) throw new ArgumentNullException(nameof(messageTexts));
        // Check everything before sending, so bad input does not leave a batch half sent.
        var batch = messageTexts.ToList();
        if (batch.Any(text => text == null))
            throw new ArgumentException("A message is null.", nameof(messageTexts));

        var sent = new List<QueueMessageReceipt>();
        try {
            foreach (var messageText in batch) {
                sent.Add(await SendMessageAsync(queueName, messageText, cancellationToken: cancellationToken).ConfigureAwait(false));
            }
            return sent;
        }
        catch (AzureStorageException error) {
            throw new AzureStorageException(
                $"Sent {sent.Count} messages to queue '{queueName}' before a failure.", error.ErrorCode, error.StatusCode, error);
        }
    }
}
