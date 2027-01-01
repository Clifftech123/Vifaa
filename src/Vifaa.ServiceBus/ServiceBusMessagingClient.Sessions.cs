namespace Vifaa.ServiceBus;

public partial class ServiceBusMessagingClient {
    /// <inheritdoc/>
    public async Task<ServiceBusSession> AcceptSessionAsync(string queueName, string? sessionId = null, CancellationToken cancellationToken = default) {
        Guard.NotBlank(queueName, nameof(queueName));
        ThrowIfDisposed();
        var receiver = await ServiceBusRequestExecutor.ExecuteAsync(
            () => sessionId == null
                ? _serviceBusClient.AcceptNextSessionAsync(queueName, cancellationToken: cancellationToken)
                : _serviceBusClient.AcceptSessionAsync(queueName, RequireSessionId(sessionId), cancellationToken: cancellationToken),
            $"Failed to accept a session of '{queueName}'.").ConfigureAwait(false);
        return new ServiceBusSession(receiver);
    }

    /// <inheritdoc/>
    public async Task<ServiceBusSession> AcceptSubscriptionSessionAsync(string topicName, string subscriptionName, string? sessionId = null, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        ThrowIfDisposed();
        var receiver = await ServiceBusRequestExecutor.ExecuteAsync(
            () => sessionId == null
                ? _serviceBusClient.AcceptNextSessionAsync(topicName, subscriptionName, cancellationToken: cancellationToken)
                : _serviceBusClient.AcceptSessionAsync(topicName, subscriptionName, RequireSessionId(sessionId), cancellationToken: cancellationToken),
            $"Failed to accept a session of '{topicName}/Subscriptions/{subscriptionName}'.").ConfigureAwait(false);
        return new ServiceBusSession(receiver);
    }

    private static string RequireSessionId(string sessionId) {
        Guard.NotBlank(sessionId, nameof(sessionId));
        return sessionId;
    }
}
