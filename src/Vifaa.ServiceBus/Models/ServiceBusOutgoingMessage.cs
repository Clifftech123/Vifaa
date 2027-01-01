namespace Vifaa.ServiceBus.Models;

/// <summary>A message to send.</summary>
public class ServiceBusOutgoingMessage {
    /// <summary>The content of the message.</summary>
    public BinaryData Body { get; set; } = BinaryData.FromString(string.Empty);

    /// <summary>Optional. An identifier. Azure uses it to drop duplicates when the queue or topic is set to.</summary>
    public string? MessageId { get; set; }

    /// <summary>Optional. A short label for the message.</summary>
    public string? Subject { get; set; }

    /// <summary>Optional. The type of the content, such as <c>application/json</c>.</summary>
    public string? ContentType { get; set; }

    /// <summary>Optional. Ties the message to another one.</summary>
    public string? CorrelationId { get; set; }

    /// <summary>Optional. How long the message is kept before it expires.</summary>
    public TimeSpan? TimeToLive { get; set; }

    /// <summary>Optional. When the message should first be delivered.</summary>
    public DateTimeOffset? ScheduledEnqueueTime { get; set; }

    /// <summary>Optional. The session the message belongs to. Required by queues and subscriptions that use sessions.</summary>
    public string? SessionId { get; set; }

    /// <summary>Optional. Keeps related messages on one partition of a partitioned queue or topic.</summary>
    public string? PartitionKey { get; set; }

    /// <summary>Optional. Where replies should be sent.</summary>
    public string? ReplyTo { get; set; }

    /// <summary>Optional. The session that replies should be sent to.</summary>
    public string? ReplyToSessionId { get; set; }

    /// <summary>Optional. The intended receiver, for an application that routes messages itself.</summary>
    public string? To { get; set; }

    /// <summary>Your own name and value pairs, which subscriptions can filter on.</summary>
    public IDictionary<string, object> Properties { get; } = new Dictionary<string, object>();

    /// <summary>Creates a message with an empty body.</summary>
    public ServiceBusOutgoingMessage() {
    }

    /// <summary>Creates a message with a text body.</summary>
    /// <param name="body">The text.</param>
    /// <exception cref="ArgumentNullException"><paramref name="body"/> is null.</exception>
    public ServiceBusOutgoingMessage(string body) => Body = BinaryData.FromString(body);
}
