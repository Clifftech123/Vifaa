using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Queues;

public partial interface IQueueClient {
    /// <summary>
    /// Sends a text message to a queue.
    /// Messages can be up to 64 KB in size.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="message">The message text to send.</param>
    /// <param name="visibilityTimeout">Optional. The time the message should be invisible after being retrieved. Maximum 7 days.</param>
    /// <param name="timeToLive">Optional. The time-to-live for the message. Maximum 7 days.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> or <paramref name="message"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task SendMessageAsync(string queueName, string message, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a binary message to a queue.
    /// The byte array is automatically converted to Base64 encoding for transmission.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="message">The binary message content to send.</param>
    /// <param name="visibilityTimeout">Optional. The time the message should be invisible after being retrieved.</param>
    /// <param name="timeToLive">Optional. The time-to-live for the message.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> is null.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task SendMessageAsync(string queueName, byte[] message, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends multiple messages to a queue in sequence.
    /// Note: Messages are sent one at a time.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="messages">The collection of messages to send.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> or <paramref name="messages"/> is null.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task SendMessagesAsync(string queueName, IEnumerable<string> messages, CancellationToken cancellationToken = default);
}
