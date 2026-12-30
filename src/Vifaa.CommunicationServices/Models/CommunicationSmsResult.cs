namespace Vifaa.CommunicationServices.Models;

/// <summary>What the service said about one recipient of an SMS message, at the moment of sending.</summary>
/// <remarks><see cref="To"/> and <see cref="ErrorMessage"/> can hold a phone number. Do not log them.</remarks>
public class CommunicationSmsResult {
    /// <summary>Creates a result, for example in a test of code that sends SMS messages.</summary>
    /// <param name="to">The number of the recipient.</param>
    /// <param name="messageId">The identifier of the message, when the service gave one.</param>
    /// <param name="accepted">Whether the service accepted the message.</param>
    /// <param name="statusCode">The HTTP status for this recipient.</param>
    /// <param name="errorMessage">Optional. Why the message was not accepted.</param>
    /// <exception cref="ArgumentNullException"><paramref name="to"/> is null.</exception>
    public CommunicationSmsResult(string to, string? messageId, bool accepted, int statusCode, string? errorMessage = null) {
        To = to ?? throw new ArgumentNullException(nameof(to));
        MessageId = messageId;
        Accepted = accepted;
        StatusCode = statusCode;
        ErrorMessage = errorMessage;
    }

    /// <summary>The number of the recipient.</summary>
    public string To { get; }

    /// <summary>The identifier of the message. A delivery report carries the same value.</summary>
    public string? MessageId { get; }

    /// <summary>Whether the service accepted the message for sending. It does not say that a phone received it.</summary>
    public bool Accepted { get; }

    /// <summary>The HTTP status for this recipient.</summary>
    public int StatusCode { get; }

    /// <summary>Why the message was not accepted, when the service said.</summary>
    public string? ErrorMessage { get; }
}
