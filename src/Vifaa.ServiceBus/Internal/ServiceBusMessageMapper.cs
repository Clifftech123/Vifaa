namespace Vifaa.ServiceBus.Internal;

/// <summary>Turns a message to send into the SDK's <see cref="ServiceBusMessage"/>.</summary>
internal static class ServiceBusMessageMapper {
    internal static ServiceBusMessage ToServiceBusMessage(ServiceBusOutgoingMessage message) {
        var outgoing = new ServiceBusMessage(message.Body);
        if (message.MessageId != null) outgoing.MessageId = message.MessageId;
        if (message.Subject != null) outgoing.Subject = message.Subject;
        if (message.ContentType != null) outgoing.ContentType = message.ContentType;
        if (message.CorrelationId != null) outgoing.CorrelationId = message.CorrelationId;
        if (message.TimeToLive != null) outgoing.TimeToLive = message.TimeToLive.Value;
        if (message.ScheduledEnqueueTime != null) outgoing.ScheduledEnqueueTime = message.ScheduledEnqueueTime.Value;
        if (message.SessionId != null) outgoing.SessionId = message.SessionId;
        if (message.PartitionKey != null) outgoing.PartitionKey = message.PartitionKey;
        if (message.ReplyTo != null) outgoing.ReplyTo = message.ReplyTo;
        if (message.ReplyToSessionId != null) outgoing.ReplyToSessionId = message.ReplyToSessionId;
        if (message.To != null) outgoing.To = message.To;
        foreach (var property in message.Properties) outgoing.ApplicationProperties.Add(property.Key, property.Value);
        return outgoing;
    }
}
