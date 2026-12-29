namespace Vifaa.Queues;

public partial class QueueStorageClient {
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
    /// The messages, or an empty list when none can be received.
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
    public async Task<IReadOnlyList<QueueMessageDetails>> ReceiveMessagesAsync(string queueName, int maxMessages = 1, TimeSpan? visibilityTimeout = null, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        EnsureValidCount(maxMessages);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.ReceiveMessagesAsync(maxMessages, visibilityTimeout, cancellationToken),
            $"Failed to receive messages from queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.Select(QueueMessageDetailsMapper.ToQueueMessageDetails).ToList();
    }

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
    /// The messages, or an empty list when there are none.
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
    public async Task<IReadOnlyList<QueueMessageDetails>> PeekMessagesAsync(string queueName, int maxMessages = 1, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        EnsureValidCount(maxMessages);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.PeekMessagesAsync(maxMessages, cancellationToken),
            $"Failed to peek at queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.Select(QueueMessageDetailsMapper.ToQueueMessageDetails).ToList();
    }

    private static void EnsureValidCount(int maxMessages) {
        if (maxMessages < 1 || maxMessages > 32)
            throw new ArgumentOutOfRangeException(nameof(maxMessages), "Ask for between 1 and 32 messages.");
    }
}
