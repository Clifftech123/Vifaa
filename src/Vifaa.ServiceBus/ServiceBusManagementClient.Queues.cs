namespace Vifaa.ServiceBus;

public partial class ServiceBusManagementClient {
    /// <inheritdoc/>
    public Task<QueueProperties> CreateQueueAsync(CreateQueueOptions options, CancellationToken cancellationToken = default) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        return SendAsync(() => _administrationClient.CreateQueueAsync(options, cancellationToken),
            $"Failed to create queue '{options.Name}'.");
    }

    /// <inheritdoc/>
    public Task<bool> CreateQueueIfNotExistsAsync(CreateQueueOptions options, CancellationToken cancellationToken = default) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        return CreateIfNotExistsAsync(() => _administrationClient.CreateQueueAsync(options, cancellationToken),
            $"Failed to create queue '{options.Name}'.");
    }

    /// <inheritdoc/>
    public Task<QueueProperties> GetQueueAsync(string queueName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(queueName, nameof(queueName));
        return SendAsync(() => _administrationClient.GetQueueAsync(queueName, cancellationToken),
            $"Failed to get queue '{queueName}'.");
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<QueueProperties> GetQueuesAsync(CancellationToken cancellationToken = default) {
        return StreamAsync(_administrationClient.GetQueuesAsync(cancellationToken), "Failed to list queues.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<QueueProperties> UpdateQueueAsync(QueueProperties queue, CancellationToken cancellationToken = default) {
        if (queue == null) throw new ArgumentNullException(nameof(queue));
        return SendAsync(() => _administrationClient.UpdateQueueAsync(queue, cancellationToken),
            $"Failed to update queue '{queue.Name}'.");
    }

    /// <inheritdoc/>
    public Task<bool> DeleteQueueAsync(string queueName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(queueName, nameof(queueName));
        return DeleteIfExistsAsync(() => _administrationClient.DeleteQueueAsync(queueName, cancellationToken),
            $"Failed to delete queue '{queueName}'.");
    }

    /// <inheritdoc/>
    public Task<bool> QueueExistsAsync(string queueName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(queueName, nameof(queueName));
        return SendAsync(() => _administrationClient.QueueExistsAsync(queueName, cancellationToken),
            $"Failed to check whether queue '{queueName}' exists.");
    }

    /// <inheritdoc/>
    public Task<QueueRuntimeProperties> GetQueueRuntimePropertiesAsync(string queueName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(queueName, nameof(queueName));
        return SendAsync(() => _administrationClient.GetQueueRuntimePropertiesAsync(queueName, cancellationToken),
            $"Failed to get the message counts of queue '{queueName}'.");
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<QueueRuntimeProperties> GetQueuesRuntimePropertiesAsync(CancellationToken cancellationToken = default) {
        return StreamAsync(_administrationClient.GetQueuesRuntimePropertiesAsync(cancellationToken), "Failed to list the message counts of queues.", cancellationToken);
    }
}
