namespace Vifaa.CommunicationServices;

public partial class CommunicationEmailClient {
    private static readonly TimeSpan s_defaultPollingInterval = TimeSpan.FromSeconds(5);

    /// <summary>
    /// The <see cref="GetEmailStatusAsync"/> operation asks the service how far a send operation has got. It reports the send
    /// operation only, not whether the email reached a mailbox.
    /// </summary>
    /// <param name="operationId">
    /// The identifier of the send operation.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="CommunicationEmailStatus"/> with the current state.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. This includes an identifier that the service
    /// does not know, which does not prove that nothing was sent. A send operation that failed is not an exception:
    /// it is returned with <see cref="CommunicationEmailState.Failed"/> and its error code. Delivery to each recipient is
    /// reported through Azure Event Grid; see <see cref="CommunicationDeliveryReport"/>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// <paramref name="operationId"/> is <see cref="Guid.Empty"/>.
    /// </exception>
    public async Task<CommunicationEmailStatus> GetEmailStatusAsync(Guid operationId, CancellationToken cancellationToken = default) {
        if (operationId == Guid.Empty) throw new ArgumentException("The operation identifier is empty.", nameof(operationId));
        return await CommunicationRequestExecutor.ExecuteAsync(async () => {
            var operation = new EmailSendOperation(operationId.ToString(), _emailClient);
            try {
                var response = await operation.UpdateStatusAsync(cancellationToken).ConfigureAwait(false);
                return CommunicationEmailStatusMapper.ToCommunicationEmailStatus(operationId, response);
            }
            // The SDK throws when the send operation itself failed. The question was answered, so report the answer.
            catch (RequestFailedException error) when (operation.HasCompleted) {
                return CommunicationEmailStatusMapper.ToFailedCommunicationEmailStatus(operationId, error);
            }
        }, $"Failed to read the status of email operation {operationId}.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="WaitForEmailAsync"/> operation asks for the status of a send operation again and again until the
    /// operation has finished. A finished operation does not mean that the email was delivered.
    /// </summary>
    /// <param name="operationId">
    /// The identifier of the send operation.
    /// </param>
    /// <param name="pollingInterval">
    /// Optional. The wait between two questions, from 1 millisecond to 5 minutes. The default is 5 seconds. The
    /// service limits how often the status may be read.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled. The wait has
    /// no time limit of its own, so use it to set one.
    /// </param>
    /// <returns>
    /// A <see cref="CommunicationEmailStatus"/> whose state is <see cref="CommunicationEmailState.OutForDelivery"/>,
    /// <see cref="CommunicationEmailState.Failed"/> or <see cref="CommunicationEmailState.Canceled"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. Cancelling stops the waiting, not the email.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// <paramref name="operationId"/> is <see cref="Guid.Empty"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="pollingInterval"/> is outside the allowed range.
    /// </exception>
    public async Task<CommunicationEmailStatus> WaitForEmailAsync(Guid operationId, TimeSpan? pollingInterval = null, CancellationToken cancellationToken = default) {
        var interval = pollingInterval ?? s_defaultPollingInterval;
        if (interval < TimeSpan.FromMilliseconds(1) || interval > TimeSpan.FromMinutes(5))
            throw new ArgumentOutOfRangeException(nameof(pollingInterval), "Use 1 millisecond to 5 minutes.");

        while (true) {
            var status = await GetEmailStatusAsync(operationId, cancellationToken).ConfigureAwait(false);
            if (status.IsFinished) return status;
            await Task.Delay(interval, cancellationToken).ConfigureAwait(false);
        }
    }
}
