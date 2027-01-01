namespace Vifaa.ServiceBus;

public partial class ServiceBusManagementClient {
    /// <inheritdoc/>
    public Task<TopicProperties> CreateTopicAsync(CreateTopicOptions options, CancellationToken cancellationToken = default) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        return SendAsync(() => _administrationClient.CreateTopicAsync(options, cancellationToken),
            $"Failed to create topic '{options.Name}'.");
    }

    /// <inheritdoc/>
    public Task<bool> CreateTopicIfNotExistsAsync(CreateTopicOptions options, CancellationToken cancellationToken = default) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        return CreateIfNotExistsAsync(() => _administrationClient.CreateTopicAsync(options, cancellationToken),
            $"Failed to create topic '{options.Name}'.");
    }

    /// <inheritdoc/>
    public Task<TopicProperties> GetTopicAsync(string topicName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        return SendAsync(() => _administrationClient.GetTopicAsync(topicName, cancellationToken),
            $"Failed to get topic '{topicName}'.");
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<TopicProperties> GetTopicsAsync(CancellationToken cancellationToken = default) {
        return StreamAsync(_administrationClient.GetTopicsAsync(cancellationToken), "Failed to list topics.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TopicProperties> UpdateTopicAsync(TopicProperties topic, CancellationToken cancellationToken = default) {
        if (topic == null) throw new ArgumentNullException(nameof(topic));
        return SendAsync(() => _administrationClient.UpdateTopicAsync(topic, cancellationToken),
            $"Failed to update topic '{topic.Name}'.");
    }

    /// <inheritdoc/>
    public Task<bool> DeleteTopicAsync(string topicName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        return DeleteIfExistsAsync(() => _administrationClient.DeleteTopicAsync(topicName, cancellationToken),
            $"Failed to delete topic '{topicName}'.");
    }

    /// <inheritdoc/>
    public Task<bool> TopicExistsAsync(string topicName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        return SendAsync(() => _administrationClient.TopicExistsAsync(topicName, cancellationToken),
            $"Failed to check whether topic '{topicName}' exists.");
    }

    /// <inheritdoc/>
    public Task<TopicRuntimeProperties> GetTopicRuntimePropertiesAsync(string topicName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        return SendAsync(() => _administrationClient.GetTopicRuntimePropertiesAsync(topicName, cancellationToken),
            $"Failed to get the message counts of topic '{topicName}'.");
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<TopicRuntimeProperties> GetTopicsRuntimePropertiesAsync(CancellationToken cancellationToken = default) {
        return StreamAsync(_administrationClient.GetTopicsRuntimePropertiesAsync(cancellationToken), "Failed to list the message counts of topics.", cancellationToken);
    }
}
