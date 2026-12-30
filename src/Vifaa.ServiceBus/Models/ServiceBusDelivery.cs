namespace Vifaa.ServiceBus.Models;

/// <summary>A received message that is locked until you settle it.</summary>
public class ServiceBusDelivery {
    internal ServiceBusDelivery(ServiceBusReceivedMessage message, ServiceBusReceiver? receiver) {
        Message = message;
        Receiver = receiver;
    }

    // A message can only be settled on the connection that received it.
    internal ServiceBusReceivedMessage Message { get; }

    internal ServiceBusReceiver? Receiver { get; }

    /// <summary>
    /// The <see cref="Create"/> operation makes a delivery for a test of code that handles messages. It was not
    /// received from Azure, so only a stand-in for <see cref="IServiceBusMessagingClient"/> can settle it.
    /// </summary>
    /// <param name="messageId">The identifier of the message.</param>
    /// <param name="body">The content of the message.</param>
    /// <param name="deliveryCount">How many times it has been delivered.</param>
    /// <param name="subject">Optional. The label of the message.</param>
    /// <param name="properties">Optional. The sender's name and value pairs.</param>
    /// <returns>A <see cref="ServiceBusDelivery"/> with these values.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="messageId"/> or <paramref name="body"/> is <c>null</c>.
    /// </exception>
    public static ServiceBusDelivery Create(string messageId, BinaryData body, int deliveryCount = 1,
        string? subject = null, IDictionary<string, object>? properties = null) {
        if (messageId == null) throw new ArgumentNullException(nameof(messageId));
        if (body == null) throw new ArgumentNullException(nameof(body));
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(body, messageId: messageId,
            subject: subject, properties: properties, deliveryCount: deliveryCount);
        return new ServiceBusDelivery(message, null);
    }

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
