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
    /// Sends a text message to a queue.
    /// <para>
    /// Messages can be up to 64 KB in size. Use visibilityTimeout to delay message processing.
    /// Messages are stored for 7 days by default, or specify a custom timeToLive.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/put-message">Put Message</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="message">The message text to send.</param>
    /// <param name="visibilityTimeout">Optional. The time the message should be invisible after being retrieved. Maximum 7 days.</param>
    /// <param name="timeToLive">Optional. The time-to-live for the message. Maximum 7 days. If not specified, defaults to 7 days.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> or <paramref name="message"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task SendMessageAsync(string queueName, string message, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        if (string.IsNullOrEmpty(message))
            throw new ArgumentNullException(nameof(message));

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            await queueClient.SendMessageAsync(message, visibilityTimeout, timeToLive, cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to send message to queue '{queueName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Sends a binary message to a queue.
    /// <para>
    /// The byte array is automatically converted to Base64 encoding for transmission.
    /// Messages can be up to 64 KB in size.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/put-message">Put Message</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="message">The binary message content to send.</param>
    /// <param name="visibilityTimeout">Optional. The time the message should be invisible after being retrieved. Maximum 7 days.</param>
    /// <param name="timeToLive">Optional. The time-to-live for the message. Maximum 7 days.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task SendMessageAsync(string queueName, byte[] message, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default) {
        if (message == null)
            throw new ArgumentNullException(nameof(message));

        var base64Message = Convert.ToBase64String(message);
        await SendMessageAsync(queueName, base64Message, visibilityTimeout, timeToLive, cancellationToken);
    }

    /// <summary>
    /// Sends multiple messages to a queue in sequence.
    /// <para>
    /// Note: Messages are sent one at a time. For high-throughput scenarios, consider using
    /// parallel processing or Azure Service Bus for batch operations.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/queues/storage-dotnet-how-to-use-queues">Use Azure Queue Storage with .NET</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="messages">The collection of messages to send.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> or <paramref name="messages"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task SendMessagesAsync(string queueName, IEnumerable<string> messages, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        if (messages == null)
            throw new ArgumentNullException(nameof(messages));

        var queueClient = _queueServiceClient.GetQueueClient(queueName);

        foreach (var message in messages) {
            await queueClient.SendMessageAsync(message, cancellationToken: cancellationToken);
        }
    }
}
