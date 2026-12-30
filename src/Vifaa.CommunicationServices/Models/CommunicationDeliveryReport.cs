namespace Vifaa.CommunicationServices.Models;

/// <summary>
/// A delivery report for one recipient, as Azure Event Grid sends it. This is the only way the service reports
/// delivery: your application has to subscribe to the events and receive them.
/// </summary>
/// <remarks><see cref="Recipient"/> and <see cref="StatusDetails"/> can hold personal data. Do not log them.</remarks>
public class CommunicationDeliveryReport {
    /// <summary>Creates a report, for example in a test of code that handles reports.</summary>
    /// <param name="channel">What the report is about.</param>
    /// <param name="messageId">The identifier of the message.</param>
    /// <param name="recipient">The address or number of the recipient.</param>
    /// <param name="status">The status the service reported.</param>
    /// <param name="statusDetails">Optional. More about the status.</param>
    /// <param name="tag">Optional. The tag of an SMS message.</param>
    /// <param name="timestamp">Optional. When the service recorded the status.</param>
    /// <exception cref="ArgumentNullException">A required value is null.</exception>
    public CommunicationDeliveryReport(CommunicationDeliveryChannel channel, string messageId, string recipient, string status,
        string? statusDetails = null, string? tag = null, DateTimeOffset? timestamp = null) {
        Channel = channel;
        MessageId = messageId ?? throw new ArgumentNullException(nameof(messageId));
        Recipient = recipient ?? throw new ArgumentNullException(nameof(recipient));
        Status = status ?? throw new ArgumentNullException(nameof(status));
        StatusDetails = statusDetails;
        Tag = tag;
        Timestamp = timestamp;
    }

    /// <summary>What the report is about.</summary>
    public CommunicationDeliveryChannel Channel { get; }

    /// <summary>
    /// For SMS, the <see cref="CommunicationSmsResult.MessageId"/> of the message. For email, the operation
    /// identifier of the send, as <see cref="CommunicationEmailStatus.OperationId"/> holds it.
    /// </summary>
    public string MessageId { get; }

    /// <summary>The address or number of the recipient.</summary>
    public string Recipient { get; }

    /// <summary>
    /// The status, such as <c>Delivered</c> or <c>Failed</c>. Email also reports <c>Bounced</c>, <c>Suppressed</c>,
    /// <c>Quarantined</c>, <c>FilteredSpam</c> and <c>Expanded</c>.
    /// </summary>
    public string Status { get; }

    /// <summary>
    /// Whether the status is <c>Delivered</c>. For email this means the recipient's mail server took the message,
    /// not that anyone read it.
    /// </summary>
    public bool IsDelivered => string.Equals(Status, "Delivered", StringComparison.OrdinalIgnoreCase);

    /// <summary>More about the status, when the service sent it.</summary>
    public string? StatusDetails { get; }

    /// <summary>The tag given when an SMS message was sent.</summary>
    public string? Tag { get; }

    /// <summary>When the service recorded the status.</summary>
    public DateTimeOffset? Timestamp { get; }

    /// <summary>
    /// The <see cref="ParseEvents"/> operation reads the body of an Event Grid request and returns its email and
    /// SMS delivery reports. It reads the Event Grid and CloudEvents formats, one event or an array of them.
    /// </summary>
    /// <param name="body">
    /// The body of the request.
    /// </param>
    /// <returns>
    /// The delivery reports. Other events are left out, so the list can be empty.
    /// </returns>
    /// <remarks>
    /// This reads text only. It does not check who sent it, and it does not answer the validation request that
    /// Event Grid sends when a webhook is subscribed. Your endpoint has to do both.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="body"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="FormatException">
    /// The body is not JSON, or a delivery report in it is incomplete.
    /// </exception>
    public static IReadOnlyList<CommunicationDeliveryReport> ParseEvents(BinaryData body) {
        if (body == null) throw new ArgumentNullException(nameof(body));
        return CommunicationDeliveryReportParser.Parse(body);
    }
}
