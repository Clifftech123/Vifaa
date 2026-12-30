namespace Vifaa.Queues;

public partial class QueueStorageClient {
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
    public async Task DeleteMessageAsync(string queueName, string messageId, string popReceipt, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        Guard.Identifier(messageId, nameof(messageId));
        Guard.NotBlank(popReceipt, nameof(popReceipt));
        await StorageRequestExecutor.ExecuteAsync(
            () => queue.DeleteMessageAsync(messageId, popReceipt, cancellationToken),
            $"Failed to delete a message from queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
    }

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
    public async Task<QueueMessageReceipt> UpdateMessageAsync(string queueName, string messageId, string popReceipt, string messageText, TimeSpan visibilityTimeout, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        Guard.Identifier(messageId, nameof(messageId));
        Guard.NotBlank(popReceipt, nameof(popReceipt));
        if (messageText == null) throw new ArgumentNullException(nameof(messageText));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.UpdateMessageAsync(messageId, popReceipt, messageText, visibilityTimeout, cancellationToken),
            $"Failed to update a message in queue '{queueName}'.", cancellationToken).ConfigureAwait(false);

        return new QueueMessageReceipt {
            MessageId = messageId,
            PopReceipt = response.Value.PopReceipt,
            NextVisibleOn = response.Value.NextVisibleOn
        };
    }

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
    public async Task ClearMessagesAsync(string queueName, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        await StorageRequestExecutor.ExecuteAsync(
            () => queue.ClearMessagesAsync(cancellationToken),
            $"Failed to clear queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
    }
}
