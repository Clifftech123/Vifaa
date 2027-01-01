namespace Vifaa.ServiceBus;

public partial class ServiceBusManagementClient {
    /// <inheritdoc/>
    public Task<SubscriptionProperties> CreateSubscriptionAsync(CreateSubscriptionOptions options, CancellationToken cancellationToken = default) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        return SendAsync(() => _administrationClient.CreateSubscriptionAsync(options, cancellationToken),
            $"Failed to create subscription '{options.SubscriptionName}'.");
    }

    /// <inheritdoc/>
    public Task<bool> CreateSubscriptionIfNotExistsAsync(CreateSubscriptionOptions options, CancellationToken cancellationToken = default) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        return CreateIfNotExistsAsync(() => _administrationClient.CreateSubscriptionAsync(options, cancellationToken),
            $"Failed to create subscription '{options.SubscriptionName}'.");
    }

    /// <inheritdoc/>
    public Task<SubscriptionProperties> GetSubscriptionAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return SendAsync(() => _administrationClient.GetSubscriptionAsync(topicName, subscriptionName, cancellationToken),
            $"Failed to get subscription '{subscriptionName}'.");
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<SubscriptionProperties> GetSubscriptionsAsync(string topicName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        return StreamAsync(_administrationClient.GetSubscriptionsAsync(topicName, cancellationToken), "Failed to list subscriptions.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SubscriptionProperties> UpdateSubscriptionAsync(SubscriptionProperties subscription, CancellationToken cancellationToken = default) {
        if (subscription == null) throw new ArgumentNullException(nameof(subscription));
        return SendAsync(() => _administrationClient.UpdateSubscriptionAsync(subscription, cancellationToken),
            $"Failed to update subscription '{subscription.SubscriptionName}'.");
    }

    /// <inheritdoc/>
    public Task<bool> DeleteSubscriptionAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return DeleteIfExistsAsync(() => _administrationClient.DeleteSubscriptionAsync(topicName, subscriptionName, cancellationToken),
            $"Failed to delete subscription '{subscriptionName}'.");
    }

    /// <inheritdoc/>
    public Task<bool> SubscriptionExistsAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return SendAsync(() => _administrationClient.SubscriptionExistsAsync(topicName, subscriptionName, cancellationToken),
            $"Failed to check whether subscription '{subscriptionName}' exists.");
    }

    /// <inheritdoc/>
    public Task<SubscriptionRuntimeProperties> GetSubscriptionRuntimePropertiesAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return SendAsync(() => _administrationClient.GetSubscriptionRuntimePropertiesAsync(topicName, subscriptionName, cancellationToken),
            $"Failed to get the message counts of subscription '{subscriptionName}'.");
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<SubscriptionRuntimeProperties> GetSubscriptionsRuntimePropertiesAsync(string topicName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        return StreamAsync(_administrationClient.GetSubscriptionsRuntimePropertiesAsync(topicName, cancellationToken), "Failed to list the message counts of subscriptions.", cancellationToken);
    }
}
