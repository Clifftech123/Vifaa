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
    /// Lists all queues in the storage account.
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/queues/storage-queues-introduction">Azure Queue Storage Overview</see>
    /// </para>
    /// </summary>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of queue names.</returns>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<string>> ListQueuesAsync(CancellationToken cancellationToken = default) {
        var queues = new List<string>();

        try {
            await foreach (var queue in _queueServiceClient.GetQueuesAsync(cancellationToken: cancellationToken)) {
                queues.Add(queue.Name);
            }

            return queues;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException("Failed to list queues.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Creates a queue if it does not already exist.
    /// <para>
    /// Queue names must be lowercase, 3-63 characters, and contain only letters, numbers, and hyphens.
    /// Queue names cannot start or end with a hyphen, and cannot have consecutive hyphens.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/naming-queues-and-metadata">Naming Queues and Metadata</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue to create.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the queue was created; false if it already existed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> CreateQueueIfNotExistsAsync(string queueName, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            var response = await queueClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            return response != null;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to create queue '{queueName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Deletes a queue if it exists.
    /// <para>
    /// Warning: Deleting a queue permanently removes all messages within it.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/queues/storage-dotnet-how-to-use-queues">Use Azure Queue Storage with .NET</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the queue was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> DeleteQueueAsync(string queueName, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            var response = await queueClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
            return response.Value;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to delete queue '{queueName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Checks if a queue exists in the storage account.
    /// </summary>
    /// <param name="queueName">The name of the queue to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the queue exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> QueueExistsAsync(string queueName, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            return await queueClient.ExistsAsync(cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to check if queue '{queueName}' exists.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Gets the approximate number of messages in a queue.
    /// <para>
    /// Note: The count is approximate and may not be exact due to the distributed nature of Azure Storage.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/queues/storage-queues-introduction">Azure Queue Storage Overview</see>
    /// </para>
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The approximate number of messages in the queue.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="queueName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<int> GetMessageCountAsync(string queueName, CancellationToken cancellationToken = default) {
        ValidateQueueName(queueName);

        try {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            var properties = await queueClient.GetPropertiesAsync(cancellationToken);
            return properties.Value.ApproximateMessagesCount;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to get message count for queue '{queueName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Maps an Azure SDK QueueMessage to a custom QueueMessageItem.
    /// Extracts all message properties including ID, pop receipt, body, and metadata.
    /// </summary>
    private static QueueMessageItem MapToQueueMessageItem(QueueMessage message) {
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
}
