namespace Vifaa.Queues;

public partial class QueueStorageClient {
    /// <summary>
    /// The <see cref="SendMessageAsync(string, string, TimeSpan?, TimeSpan?, CancellationToken)"/> operation
    /// adds a text message to a queue. A message can be up to 64 KiB.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="message">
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
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or white space.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task SendMessageAsync(string queueName, string message, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        if (message == null) throw new ArgumentNullException(nameof(message));
        await StorageRequestExecutor.ExecuteAsync(
            () => queue.SendMessageAsync(message, visibilityTimeout, timeToLive, cancellationToken),
            $"Failed to send a message to queue '{queueName}'.").ConfigureAwait(false);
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
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or white space.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task SendMessageAsync(string queueName, byte[] content, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default) {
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
    /// <param name="messages">
    /// The texts of the messages.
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
    /// A name is <c>null</c>, empty or white space.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task SendMessagesAsync(string queueName, IEnumerable<string> messages, CancellationToken cancellationToken = default) {
        Guard.NotBlank(queueName, nameof(queueName));
        if (messages == null) throw new ArgumentNullException(nameof(messages));

        var sent = 0;
        try {
            foreach (var message in messages) {
                await SendMessageAsync(queueName, message, cancellationToken: cancellationToken).ConfigureAwait(false);
                sent++;
            }
        }
        catch (AzureStorageException error) {
            throw new AzureStorageException(
                $"Sent {sent} messages to queue '{queueName}' before a failure.", error.ErrorCode, error.StatusCode, error);
        }
    }
}
