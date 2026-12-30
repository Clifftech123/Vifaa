namespace Vifaa.CommunicationServices.Models;

/// <summary>An email to send.</summary>
public class CommunicationEmailMessage {
    /// <summary>The address the email is sent from. It belongs to a domain that is connected to the resource.</summary>
    public string SenderAddress { get; set; } = string.Empty;

    /// <summary>The main recipients.</summary>
    public IList<CommunicationEmailAddress> To { get; } = new List<CommunicationEmailAddress>();

    /// <summary>The recipients of a copy.</summary>
    public IList<CommunicationEmailAddress> Cc { get; } = new List<CommunicationEmailAddress>();

    /// <summary>The recipients of a copy that the others do not see.</summary>
    public IList<CommunicationEmailAddress> Bcc { get; } = new List<CommunicationEmailAddress>();

    /// <summary>Optional. Where replies should go.</summary>
    public IList<CommunicationEmailAddress> ReplyTo { get; } = new List<CommunicationEmailAddress>();

    /// <summary>The subject.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>The body as plain text. Set this, <see cref="HtmlBody"/>, or both.</summary>
    public string? PlainTextBody { get; set; }

    /// <summary>The body as HTML. Encode any text from users before you put it in.</summary>
    public string? HtmlBody { get; set; }

    /// <summary>Optional. Files sent with the email.</summary>
    public IList<CommunicationEmailAttachment> Attachments { get; } = new List<CommunicationEmailAttachment>();

    /// <summary>Optional. Extra headers of the email.</summary>
    public IDictionary<string, string> Headers { get; } = new Dictionary<string, string>();

    /// <summary>Optional. Turns off open and click tracking for this email when true.</summary>
    public bool? DisableEngagementTracking { get; set; }

    /// <summary>
    /// Optional. The identifier of the send operation. Vifaa creates one when this is not set. Set a new one for
    /// each email, and keep it, so that you can ask about a send whose outcome you did not learn.
    /// </summary>
    public Guid? OperationId { get; set; }

    /// <summary>Creates an empty email.</summary>
    public CommunicationEmailMessage() {
    }

    /// <summary>Creates an email to one recipient. Set a body before you send it.</summary>
    /// <param name="senderAddress">The address the email is sent from.</param>
    /// <param name="recipientAddress">The address of the recipient.</param>
    /// <param name="subject">The subject.</param>
    /// <exception cref="ArgumentNullException">A value is null.</exception>
    /// <exception cref="ArgumentException">The recipient address is empty.</exception>
    public CommunicationEmailMessage(string senderAddress, string recipientAddress, string subject) {
        SenderAddress = senderAddress ?? throw new ArgumentNullException(nameof(senderAddress));
        Subject = subject ?? throw new ArgumentNullException(nameof(subject));
        To.Add(new CommunicationEmailAddress(recipientAddress));
    }
}
