namespace Vifaa.CommunicationServices;

/// <summary>Sends email with Azure Communication Services and reports how far each send has got.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddCommunicationEmail(...)</c> and inject this interface.</para>
/// <para>Azure Communication Services Email is being retired on 30 September 2028, and Microsoft has limited new sign-ups since 23 October 2026. Read the guide before you build on it.</para>
/// <para>Vifaa never writes addresses or message content to an exception.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/communicationservices.md">the Vifaa Communication Services guide</see>.</para>
/// </remarks>
public interface ICommunicationEmailClient {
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
    Task<CommunicationEmailStatus> SendEmailAsync(CommunicationEmailMessage message, CancellationToken cancellationToken = default);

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
    Task<CommunicationEmailStatus> GetEmailStatusAsync(Guid operationId, CancellationToken cancellationToken = default);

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
    Task<CommunicationEmailStatus> WaitForEmailAsync(Guid operationId, TimeSpan? pollingInterval = null, CancellationToken cancellationToken = default);
}
