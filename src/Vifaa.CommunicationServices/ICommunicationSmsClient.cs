namespace Vifaa.CommunicationServices;

/// <summary>Sends SMS messages with Azure Communication Services.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddCommunicationSms(...)</c> and inject this interface.</para>
/// <para>Azure Communication Services SMS is being retired on 30 September 2028, and Microsoft has limited new sign-ups since 23 October 2026. Read the guide before you build on it.</para>
/// <para>There is no operation that reads whether a message was delivered. Delivery reports arrive through Azure Event Grid; see <see cref="CommunicationDeliveryReport"/>.</para>
/// <para>Vifaa never writes phone numbers or message text to an exception.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/communicationservices.md">the Vifaa Communication Services guide</see>.</para>
/// </remarks>
public interface ICommunicationSmsClient {
    /// <summary>
    /// The <see cref="SendSmsAsync"/> operation asks Azure to send one SMS message to one number. A successful call means that
    /// the service accepted the message, not that a phone received it.
    /// </summary>
    /// <param name="from">
    /// The sender: a phone number, short code or alphanumeric sender ID that belongs to the resource.
    /// </param>
    /// <param name="to">
    /// The number of the recipient in E.164 format, such as <c>+14255550123</c>.
    /// </param>
    /// <param name="message">
    /// The text to send.
    /// </param>
    /// <param name="options">
    /// Optional. Asks for a delivery report, and tags the message.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="CommunicationSmsResult"/> with the message identifier.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. The request is sent once: a client that Vifaa
    /// creates never retries it, so that Vifaa cannot send a message twice. If the failure was a timeout, a lost
    /// connection or a cancellation, the service may still have accepted the message, and there is no operation to
    /// ask about it. An Azure SDK client that you supplied keeps its own retry settings. It is also thrown when the
    /// service rejects the recipient.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<CommunicationSmsResult> SendSmsAsync(string from, string to, string message, CommunicationSmsSendOptions? options = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendSmsToRecipientsAsync"/> operation asks Azure to send the same SMS message to several numbers in one
    /// request. The service may accept some recipients and reject others.
    /// </summary>
    /// <param name="from">
    /// The sender: a phone number, short code or alphanumeric sender ID that belongs to the resource.
    /// </param>
    /// <param name="to">
    /// The numbers of the recipients in E.164 format.
    /// </param>
    /// <param name="message">
    /// The text to send.
    /// </param>
    /// <param name="options">
    /// Optional. Asks for delivery reports, and tags the messages.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A list with one <see cref="CommunicationSmsResult"/> for each result the service returns. Check
    /// <see cref="CommunicationSmsResult.Accepted"/> on every one.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. The request is sent once: a client that Vifaa
    /// creates never retries it, so that Vifaa cannot send a message twice. If the failure was a timeout, a lost
    /// connection or a cancellation, the service may still have accepted the message, and there is no operation to
    /// ask about it. An Azure SDK client that you supplied keeps its own retry settings. A rejected recipient is
    /// not an exception here.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<CommunicationSmsResult>> SendSmsToRecipientsAsync(string from, IEnumerable<string> to, string message, CommunicationSmsSendOptions? options = null, CancellationToken cancellationToken = default);
}
