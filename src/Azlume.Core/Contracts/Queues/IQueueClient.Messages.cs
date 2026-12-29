using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Queues;

/// <summary>
/// Interface for Azure Queue Storage operations.
/// Provides comprehensive methods for managing queues and messages.
/// This is a simplified wrapper around the Azure.Storage.Queues SDK.
/// </summary>

public partial interface IQueueClient : IDisposable {
    /// <summary>
    /// Deletes a message from a queue after processing.
    /// You must provide the message ID and pop receipt obtained from ReceiveMessagesAsync.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="messageId">The message ID.</param>
    /// <param name="popReceipt">The pop receipt from when the message was received.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task DeleteMessageAsync(string queueName, string messageId, string popReceipt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a message's content and/or extends its visibility timeout.
    /// Returns an updated pop receipt for future operations.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="messageId">The message ID.</param>
    /// <param name="popReceipt">The current pop receipt from when the message was received.</param>
    /// <param name="message">The new message content.</param>
    /// <param name="visibilityTimeout">The new visibility timeout.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>An updated message item with the new pop receipt.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any required parameter is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<QueueMessageItem> UpdateMessageAsync(string queueName, string messageId, string popReceipt, string message, TimeSpan visibilityTimeout, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all messages from a queue.
    /// Warning: This operation permanently deletes all messages in the queue and cannot be undone.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task ClearMessagesAsync(string queueName, CancellationToken cancellationToken = default);
}
