namespace Vifaa.Queues.Internal;

/// <summary>Turns Azure SDK messages into <see cref="QueueMessageDetails"/>.</summary>
internal static class QueueMessageMapper {
    /// <summary>Maps a received message.</summary>
    internal static QueueMessageDetails ToDetails(QueueMessage message) => new QueueMessageDetails {
        MessageId = message.MessageId,
        PopReceipt = message.PopReceipt,
        Text = message.Body.ToString(),
        DequeueCount = message.DequeueCount,
        InsertedOn = message.InsertedOn,
        ExpiresOn = message.ExpiresOn,
        NextVisibleOn = message.NextVisibleOn
    };

    /// <summary>Maps a peeked message, which has no pop receipt.</summary>
    internal static QueueMessageDetails ToDetails(PeekedMessage message) => new QueueMessageDetails {
        MessageId = message.MessageId,
        Text = message.Body.ToString(),
        DequeueCount = message.DequeueCount,
        InsertedOn = message.InsertedOn,
        ExpiresOn = message.ExpiresOn
    };
}
