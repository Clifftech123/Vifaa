namespace Vifaa.CommunicationServices;

public partial class CommunicationSmsClient {
    private const string SendFailure = "Failed to send an SMS message.";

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
    public async Task<CommunicationSmsResult> SendSmsAsync(string from, string to, string message, CommunicationSmsSendOptions? options = null, CancellationToken cancellationToken = default) {
        CommunicationSmsArguments.Require(from, message);
        CommunicationSmsArguments.RequireNumber(to, nameof(to));
        var response = await CommunicationRequestExecutor.ExecuteAsync(
            () => _smsClient.SendAsync(from, to, message, CommunicationSmsResultMapper.ToSmsSendOptions(options), cancellationToken),
            SendFailure, cancellationToken).ConfigureAwait(false);
        var result = CommunicationSmsResultMapper.ToCommunicationSmsResult(response.Value);
        // A single rejected recipient means nothing was sent, which a caller must not miss. The service's text
        // is left out of the exception, because it can name the number.
        if (!result.Accepted)
            throw new AzureServiceException("The service did not accept the SMS message.", null, result.StatusCode, null);
        return result;
    }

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
    public async Task<IReadOnlyList<CommunicationSmsResult>> SendSmsToRecipientsAsync(string from, IEnumerable<string> to, string message, CommunicationSmsSendOptions? options = null, CancellationToken cancellationToken = default) {
        CommunicationSmsArguments.Require(from, message);
        if (to == null) throw new ArgumentNullException(nameof(to));
        var recipients = to.ToList();
        if (recipients.Count == 0) throw new ArgumentException("Give at least one recipient.", nameof(to));
        foreach (var recipient in recipients) CommunicationSmsArguments.RequireNumber(recipient, nameof(to));

        var response = await CommunicationRequestExecutor.ExecuteAsync(
            () => _smsClient.SendAsync(from, recipients, message, CommunicationSmsResultMapper.ToSmsSendOptions(options), cancellationToken),
            SendFailure, cancellationToken).ConfigureAwait(false);
        return response.Value.Select(CommunicationSmsResultMapper.ToCommunicationSmsResult).ToList();
    }
}
