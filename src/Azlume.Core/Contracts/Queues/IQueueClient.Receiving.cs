using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Queues;

public partial interface IQueueClient {
    /// <summary>
    /// Receives and removes messages from a queue, making them invisible to other consumers.
    /// Retrieved messages must be deleted explicitly after processing. Maximum 32 messages can be retrieved at once.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="maxMessages">The maximum number of messages to retrieve (1-32). Defaults to 1.</param>
    /// <param name="visibilityTimeout">Optional. The time the messages should remain invisible.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of received messages.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxMessages"/> is not between 1 and 32.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<IEnumerable<QueueMessageItem>> ReceiveMessagesAsync(string queueName, int maxMessages = 1, TimeSpan? visibilityTimeout = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Peeks at messages without removing them from the queue or affecting their visibility.
    /// Peeked messages remain visible to all consumers and do not provide a pop receipt.
    /// Maximum 32 messages can be peeked at once.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="maxMessages">The maximum number of messages to peek (1-32). Defaults to 1.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of peeked messages (without pop receipt).</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxMessages"/> is not between 1 and 32.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<IEnumerable<QueueMessageItem>> PeekMessagesAsync(string queueName, int maxMessages = 1, CancellationToken cancellationToken = default);
}
