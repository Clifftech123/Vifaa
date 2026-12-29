using Azure.Storage.Queues.Models;
using Vifaa.Queues.Models;

namespace Vifaa.Queues.Internal;

/// <summary>Turns Azure SDK messages into <see cref="QueueMessageItem"/>.</summary>
internal static class QueueMessageMapper {
    /// <summary>
    /// Maps an Azure SDK QueueMessage to a custom QueueMessageItem.
    /// Extracts all message properties including ID, pop receipt, body, and metadata.
    /// </summary>
    internal static QueueMessageItem FromReceived(QueueMessage message) {
        return new QueueMessageItem {
            MessageId = message.MessageId,
            PopReceipt = message.PopReceipt,
            MessageText = message.Body.ToString(),
            MessageBytes = message.Body.ToMemory().ToArray(),
            DequeueCount = (int)message.DequeueCount,
            InsertedOn = message.InsertedOn,
            ExpiresOn = message.ExpiresOn,
            NextVisibleOn = message.NextVisibleOn
        };
    }

    /// <summary>Maps a peeked message, which has no pop receipt because it stays in the queue.</summary>
    internal static QueueMessageItem FromPeeked(PeekedMessage message) {
        return new QueueMessageItem {
            MessageId = message.MessageId,
            MessageText = message.Body.ToString(),
            DequeueCount = (int)message.DequeueCount,
            InsertedOn = message.InsertedOn,
            ExpiresOn = message.ExpiresOn
        };
    }
}
