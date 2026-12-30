namespace Vifaa.ServiceBus;

public partial class ServiceBusMessagingClient {
    /// <summary>
    /// The <see cref="CompleteMessageAsync"/> operation removes a message that you have handled.
    /// </summary>
    /// <param name="delivery">
    /// The delivery returned when the message was received by this client.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task CompleteMessageAsync(ServiceBusDelivery delivery, CancellationToken cancellationToken = default) {
        var receiver = GetReceiver(delivery);
        await ServiceBusRequestExecutor.ExecuteAsync(
            () => receiver.CompleteMessageAsync(delivery.Message, cancellationToken),
            $"Failed to settle message '{delivery.MessageId}'.").ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="AbandonMessageAsync"/> operation releases the lock, so that the message is delivered
    /// again.
    /// </summary>
    /// <param name="delivery">
    /// The delivery returned when the message was received by this client.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task AbandonMessageAsync(ServiceBusDelivery delivery, CancellationToken cancellationToken = default) {
        var receiver = GetReceiver(delivery);
        await ServiceBusRequestExecutor.ExecuteAsync(
            () => receiver.AbandonMessageAsync(delivery.Message, cancellationToken: cancellationToken),
            $"Failed to settle message '{delivery.MessageId}'.").ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="DeadLetterMessageAsync"/> operation moves a message that cannot be handled to the
    /// dead-letter queue.
    /// </summary>
    /// <param name="delivery">
    /// The delivery returned when the message was received by this client.
    /// </param>
    /// <param name="reason">
    /// Optional. A short reason, kept with the message.
    /// </param>
    /// <param name="description">
    /// Optional. More detail, kept with the message.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task DeadLetterMessageAsync(ServiceBusDelivery delivery, string? reason = null, string? description = null, CancellationToken cancellationToken = default) {
        var receiver = GetReceiver(delivery);
        await ServiceBusRequestExecutor.ExecuteAsync(
            () => receiver.DeadLetterMessageAsync(delivery.Message, reason, description, cancellationToken),
            $"Failed to settle message '{delivery.MessageId}'.").ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="RenewMessageLockAsync"/> operation extends the lock while long work continues.
    /// </summary>
    /// <param name="delivery">
    /// The delivery returned when the message was received by this client.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task RenewMessageLockAsync(ServiceBusDelivery delivery, CancellationToken cancellationToken = default) {
        var receiver = GetReceiver(delivery);
        await ServiceBusRequestExecutor.ExecuteAsync(
            () => receiver.RenewMessageLockAsync(delivery.Message, cancellationToken),
            $"Failed to renew the lock of message '{delivery.MessageId}'.").ConfigureAwait(false);
    }

    private static ServiceBusReceiver GetReceiver(ServiceBusDelivery delivery) {
        if (delivery == null) throw new ArgumentNullException(nameof(delivery));
        return delivery.Receiver
            ?? throw new ArgumentException("This delivery was not received from Azure, so it cannot be settled.", nameof(delivery));
    }
}
