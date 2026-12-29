namespace Vifaa.Queues.Internal;

/// <summary>Turns Azure SDK messages into <see cref="QueueMessageDetails"/>.</summary>
internal static class QueueMessageDetailsMapper {
    /// <summary>Maps a received message.</summary>
    internal static QueueMessageDetails ToQueueMessageDetails(QueueMessage message) => new QueueMessageDetails {
        MessageId = message.MessageId,
        PopReceipt = message.PopReceipt,
        MessageText = message.Body.ToString(),
        DequeueCount = message.DequeueCount,
        InsertedOn = message.InsertedOn,
        ExpiresOn = message.ExpiresOn,
        NextVisibleOn = message.NextVisibleOn
    };

    /// <summary>Maps a peeked message, which has no pop receipt.</summary>
    internal static QueueMessageDetails ToQueueMessageDetails(PeekedMessage message) => new QueueMessageDetails {
        MessageId = message.MessageId,
        MessageText = message.Body.ToString(),
        DequeueCount = message.DequeueCount,
        InsertedOn = message.InsertedOn,
        ExpiresOn = message.ExpiresOn
    };
}
