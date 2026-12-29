using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Core.Domain.Abstractions;

public partial interface ITableClient {
    /// <summary>
    /// Executes multiple operations as a batch transaction.
    /// All operations in a batch must operate on entities with the same partition key.
    /// The batch is atomic - either all operations succeed or all fail. Maximum of 100 operations per batch.
    /// </summary>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="actions">The collection of batch actions to execute.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="actions"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails (e.g., mixed partition keys, too many operations).</exception>
    Task ExecuteBatchAsync(string tableName, IEnumerable<TableTransactionAction> actions, CancellationToken cancellationToken = default);
}
