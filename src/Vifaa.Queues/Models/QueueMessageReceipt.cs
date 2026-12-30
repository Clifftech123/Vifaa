namespace Vifaa.Queues.Models;

/// <summary>What Azure returns after a message is sent or updated.</summary>
public class QueueMessageReceipt {
    /// <summary>The identifier of the message.</summary>
    public string MessageId { get; set; } = string.Empty;

    /// <summary>Use it to update or delete the message. After an update, the older receipt no longer works.</summary>
    public string PopReceipt { get; set; } = string.Empty;

    /// <summary>When the message can be received again.</summary>
    public DateTimeOffset NextVisibleOn { get; set; }
}
