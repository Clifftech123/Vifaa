using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Azlume.Core;
using Azlume.Core.Domain.Models;

namespace Azlume.Queues;

public partial class QueueClient {
    /// <summary>
    /// Receives and removes messages from a queue, making them invisible to other consumers.
    /// <para>
    /// Retrieved messages are hidden from other consumers for the visibility timeout period.
    /// You must delete the message explicitly using <see cref="DeleteMessageAsync"/> after processing.
    /// Maximum 32 messages can be retrieved at once.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/get-messages">Get Messages</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="maxMessages">The maximum number of messages to retrieve (1-32). Defaults to 1.</param>
    /// <param name="visibilityTimeout">Optional. The time the messages should remain invisible. Defaults to 30 seconds. Maximum 7 days.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of received messages.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxMessages"/> is not between 1 and 32.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<QueueMessageItem>> ReceiveMessagesAsync(string queueName, int maxMessages = 1, TimeSpan? visibilityTimeout = null, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        if (maxMessages < 1 || maxMessages > 32)
            throw new ArgumentOutOfRangeException(nameof(maxMessages), "Must be between 1 and 32.");

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            var response = await queueClient.ReceiveMessagesAsync(maxMessages, visibilityTimeout, cancellationToken);

            return response.Value.Select(MapToQueueMessageItem).ToList();
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to receive messages from queue '{queueName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Peeks at messages without removing them from the queue or affecting their visibility.
    /// <para>
    /// Peeked messages remain visible to all consumers and do not provide a pop receipt.
    /// Use this to preview messages without committing to processing them.
    /// Maximum 32 messages can be peeked at once.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/peek-messages">Peek Messages</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="maxMessages">The maximum number of messages to peek (1-32). Defaults to 1.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of peeked messages (without pop receipt).</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxMessages"/> is not between 1 and 32.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<QueueMessageItem>> PeekMessagesAsync(string queueName, int maxMessages = 1, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        if (maxMessages < 1 || maxMessages > 32)
            throw new ArgumentOutOfRangeException(nameof(maxMessages), "Must be between 1 and 32.");

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            var response = await queueClient.PeekMessagesAsync(maxMessages, cancellationToken);

            return response.Value.Select(msg => new QueueMessageItem {
                MessageId = msg.MessageId,
                MessageText = msg.Body.ToString(),
                DequeueCount = (int)msg.DequeueCount,
                InsertedOn = msg.InsertedOn,
                ExpiresOn = msg.ExpiresOn
            }).ToList();
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to peek messages from queue '{queueName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
