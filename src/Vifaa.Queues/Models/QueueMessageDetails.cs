namespace Vifaa.Queues.Models;

/// <summary>A message read from a queue.</summary>
public class QueueMessageDetails {
    /// <summary>The identifier Azure gave the message.</summary>
    public string MessageId { get; set; } = string.Empty;

    /// <summary>Needed to update or delete the message. It is null for a peeked message.</summary>
    public string? PopReceipt { get; set; }

    /// <summary>The text of the message.</summary>
    public string MessageText { get; set; } = string.Empty;

    /// <summary>How many times the message has been received. A high number can mean handling it keeps failing.</summary>
    public long DequeueCount { get; set; }

    /// <summary>When the message was added to the queue.</summary>
    public DateTimeOffset? InsertedOn { get; set; }

    /// <summary>When Azure will remove the message.</summary>
    public DateTimeOffset? ExpiresOn { get; set; }

    /// <summary>When the message can be received again.</summary>
    public DateTimeOffset? NextVisibleOn { get; set; }

    /// <summary>Returns the bytes of a message that was sent as bytes. Only call it for such messages: some ordinary text also decodes.</summary>
    /// <returns>The original bytes.</returns>
    /// <exception cref="FormatException">The text is not Base64, so the message was not sent as bytes.</exception>
    public byte[] GetBytes() => Convert.FromBase64String(MessageText);
}
