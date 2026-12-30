namespace Vifaa.ServiceBus.Models;

/// <summary>A received message that is locked until you settle it.</summary>
public class ServiceBusDelivery {
    internal ServiceBusDelivery(ServiceBusReceivedMessage message, ServiceBusReceiver receiver) {
        Message = message;
        Receiver = receiver;
    }

    // A message can only be settled on the connection that received it.
    internal ServiceBusReceivedMessage Message { get; }

    internal ServiceBusReceiver Receiver { get; }

    /// <summary>The identifier of the message.</summary>
    public string MessageId => Message.MessageId;

    /// <summary>The content. Use <c>Body.ToString()</c> for text.</summary>
    public BinaryData Body => Message.Body;

    /// <summary>The label given by the sender.</summary>
    public string? Subject => Message.Subject;

    /// <summary>The type of the content.</summary>
    public string? ContentType => Message.ContentType;

    /// <summary>The identifier that ties this message to another one.</summary>
    public string? CorrelationId => Message.CorrelationId;

    /// <summary>How many times the message has been delivered.</summary>
    public int DeliveryCount => Message.DeliveryCount;

    /// <summary>When the message entered the queue or subscription.</summary>
    public DateTimeOffset EnqueuedOn => Message.EnqueuedTime;

    /// <summary>When the lock ends. Settle or renew before then.</summary>
    public DateTimeOffset LockedUntil => Message.LockedUntil;

    /// <summary>The sender's own name and value pairs.</summary>
    public IReadOnlyDictionary<string, object> Properties => Message.ApplicationProperties;
}
