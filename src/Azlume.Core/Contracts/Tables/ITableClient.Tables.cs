using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Core.Domain.Abstractions;

public partial interface ITableClient {
    /// <summary>
    /// Lists all tables in the storage account.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of table names.</returns>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task<IEnumerable<string>> ListTablesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a table if it does not already exist.
    /// Table names must be alphanumeric, cannot start with a number, and must be between 3-63 characters.
    /// </summary>
    /// <param name="tableName">The name of the table to create.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the table was created; false if it already existed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> CreateTableIfNotExistsAsync(string tableName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a table if it exists.
    /// Warning: Deleting a table permanently removes all entities within it.
    /// </summary>
    /// <param name="tableName">The name of the table to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the table was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> DeleteTableAsync(string tableName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a table exists in the storage account.
    /// </summary>
    /// <param name="tableName">The name of the table to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the table exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> TableExistsAsync(string tableName, CancellationToken cancellationToken = default);
}
