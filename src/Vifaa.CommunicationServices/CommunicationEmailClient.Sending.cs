namespace Vifaa.CommunicationServices;

public partial class CommunicationEmailClient {
    /// <summary>
    /// The <see cref="SendEmailAsync"/> operation asks Azure to send one email. It returns as soon as the service has accepted
    /// the request, which is before the email is sent or delivered.
    /// </summary>
    /// <param name="message">
    /// The email to send. It needs a sender, at least one recipient, a subject and a text or HTML body.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="CommunicationEmailStatus"/> with the operation identifier to pass to <see cref="GetEmailStatusAsync"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. The request is sent once: a client that Vifaa
    /// creates never retries it, so that Vifaa cannot send an email twice. If the failure was a timeout, a lost
    /// connection or a cancellation, the service may still have accepted the email. Set
    /// <see cref="CommunicationEmailMessage.OperationId"/> before you send, and ask <see cref="GetEmailStatusAsync"/> about it before you
    /// send again. An Azure SDK client that you supplied keeps its own retry settings.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<CommunicationEmailStatus> SendEmailAsync(CommunicationEmailMessage message, CancellationToken cancellationToken = default) {
        if (message == null) throw new ArgumentNullException(nameof(message));
        var email = CommunicationEmailMessageMapper.ToEmailMessage(message);
        if (message.OperationId == Guid.Empty) throw new ArgumentException("The operation identifier is empty.", nameof(message));
        var operationId = message.OperationId ?? Guid.NewGuid();
        return await CommunicationRequestExecutor.ExecuteAsync(async () => {
            var operation = await _emailClient.SendAsync(WaitUntil.Started, email, operationId, cancellationToken).ConfigureAwait(false);
            return CommunicationEmailStatusMapper.ToCommunicationEmailStatus(operationId, operation.GetRawResponse());
        }, $"Failed to send an email (operation {operationId}). Unless the service rejected it, check its status before sending again.",
            cancellationToken).ConfigureAwait(false);
    }
}
