namespace Vifaa.Queues;

public partial class QueueStorageClient {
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
    public IAsyncEnumerable<string> GetQueuesAsync(CancellationToken cancellationToken = default) =>
        StorageRequestExecutor.StreamAsync(
            _serviceClient.GetQueuesAsync(cancellationToken: cancellationToken),
            queue => queue.Name,
            "Failed to list queues.",
            cancellationToken);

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
    public async Task<bool> CreateQueueIfNotExistsAsync(string queueName, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.CreateIfNotExistsAsync(cancellationToken: cancellationToken),
            $"Failed to create queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
        return response != null;
    }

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
    public async Task<bool> DeleteQueueAsync(string queueName, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.DeleteIfExistsAsync(cancellationToken: cancellationToken),
            $"Failed to delete queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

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
    public async Task<bool> QueueExistsAsync(string queueName, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.ExistsAsync(cancellationToken),
            $"Failed to check whether queue '{queueName}' exists.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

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
    /// The approximate number of messages.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    public async Task<int> GetApproximateMessageCountAsync(string queueName, CancellationToken cancellationToken = default) {
        var queue = GetQueue(queueName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => queue.GetPropertiesAsync(cancellationToken),
            $"Failed to count the messages in queue '{queueName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.ApproximateMessagesCount;
    }
}
