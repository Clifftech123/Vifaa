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
    /// Deletes a message from a queue after processing.
    /// <para>
    /// You must provide the message ID and pop receipt obtained from <see cref="ReceiveMessagesAsync"/>.
    /// Messages must be deleted within the visibility timeout period, or they become visible again.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/delete-message2">Delete Message</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="messageId">The message ID.</param>
    /// <param name="popReceipt">The pop receipt from when the message was received.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task DeleteMessageAsync(string queueName, string messageId, string popReceipt, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        if (string.IsNullOrEmpty(messageId))
            throw new ArgumentNullException(nameof(messageId));

        if (string.IsNullOrEmpty(popReceipt))
            throw new ArgumentNullException(nameof(popReceipt));

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            await queueClient.DeleteMessageAsync(messageId, popReceipt, cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to delete message from queue '{queueName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Updates a message's content and/or extends its visibility timeout.
    /// <para>
    /// Use this to extend processing time for a message or update its content.
    /// You must provide the message ID and current pop receipt.
    /// Returns an updated pop receipt for future operations.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/update-message">Update Message</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="messageId">The message ID.</param>
    /// <param name="popReceipt">The current pop receipt from when the message was received.</param>
    /// <param name="message">The new message content.</param>
    /// <param name="visibilityTimeout">The new visibility timeout (how long the message remains invisible).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>An updated message item with the new pop receipt.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any required parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<QueueMessageItem> UpdateMessageAsync(string queueName, string messageId, string popReceipt, string message, TimeSpan visibilityTimeout, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        if (string.IsNullOrEmpty(messageId))
            throw new ArgumentNullException(nameof(messageId));

        if (string.IsNullOrEmpty(popReceipt))
            throw new ArgumentNullException(nameof(popReceipt));

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            var response = await queueClient.UpdateMessageAsync(messageId, popReceipt, message, visibilityTimeout, cancellationToken);

            return new QueueMessageItem {
                MessageId = messageId,
                PopReceipt = response.Value.PopReceipt,
                MessageText = message,
                NextVisibleOn = response.Value.NextVisibleOn
            };
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to update message in queue '{queueName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Clears all messages from a queue.
    /// <para>
    /// Warning: This operation permanently deletes all messages in the queue and cannot be undone.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/clear-messages">Clear Messages</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task ClearMessagesAsync(string queueName, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            await queueClient.ClearMessagesAsync(cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to clear messages from queue '{queueName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
