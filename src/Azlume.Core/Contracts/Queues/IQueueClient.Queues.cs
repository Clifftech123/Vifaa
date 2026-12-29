using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Queues;

public partial interface IQueueClient {
    /// <summary>
    /// Lists all queues in the storage account.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of queue names.</returns>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<IEnumerable<string>> ListQueuesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a queue if it does not already exist.
    /// Queue names must be lowercase, 3-63 characters, and contain only letters, numbers, and hyphens.
    /// </summary>
    /// <param name="queueName">The name of the queue to create.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the queue was created; false if it already existed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> CreateQueueIfNotExistsAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a queue if it exists.
    /// Warning: Deleting a queue permanently removes all messages within it.
    /// </summary>
    /// <param name="queueName">The name of the queue to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the queue was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> DeleteQueueAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a queue exists in the storage account.
    /// </summary>
    /// <param name="queueName">The name of the queue to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the queue exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> QueueExistsAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the approximate number of messages in a queue.
    /// Note: The count is approximate and may not be exact due to the distributed nature of Azure Storage.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The approximate number of messages in the queue.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<int> GetMessageCountAsync(string queueName, CancellationToken cancellationToken = default);
}
