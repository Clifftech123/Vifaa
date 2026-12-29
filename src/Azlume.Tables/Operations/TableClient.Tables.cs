using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using Azlume.Core;
using Azlume.Core.Domain.Abstractions;
using Azlume.Core.Domain.Models;
using AzureTableEntity = Azure.Data.Tables.TableEntity;
using CustomITableEntity = Azlume.Core.Domain.Models.ITableEntity;

namespace Azlume.Tables;

public partial class TableClient {
    /// <summary>
    /// Lists all tables in the storage account.
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/tables/table-storage-design">Azure Table Storage Design</see>
    /// </para>
    /// </summary>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of table names.</returns>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<string>> ListTablesAsync(CancellationToken cancellationToken = default) {
        var tables = new List<string>();

        try {
            await foreach (var table in _tableServiceClient.QueryAsync(cancellationToken: cancellationToken)) {
                tables.Add(table.Name);
            }

            return tables;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException("Failed to list tables.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Creates a table if it does not already exist.
    /// <para>
    /// Table names must be alphanumeric, cannot start with a number, and must be between 3-63 characters.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/understanding-the-table-service-data-model">Understanding the Table Service Data Model</see>
    /// </para>
    /// </summary>
    /// <param name="tableName">The name of the table to create.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the table was created; false if it already existed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> CreateTableIfNotExistsAsync(string tableName, CancellationToken cancellationToken = default) {
        ValidateTableName(tableName);

        try {
            var response = await _tableServiceClient.CreateTableIfNotExistsAsync(tableName, cancellationToken);
            return response != null;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to create table '{tableName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Deletes a table if it exists.
    /// <para>
    /// Warning: Deleting a table permanently removes all entities within it.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/tables/table-storage-how-to-use-dotnet">Use Azure Table Storage with .NET</see>
    /// </para>
    /// </summary>
    /// <param name="tableName">The name of the table to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the table was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> DeleteTableAsync(string tableName, CancellationToken cancellationToken = default) {
        ValidateTableName(tableName);

        try {
            await _tableServiceClient.DeleteTableAsync(tableName, cancellationToken);
            return true;
        }
        catch (RequestFailedException ex) when (ex.Status == 404) {
            return false;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to delete table '{tableName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Checks if a table exists in the storage account.
    /// </summary>
    /// <param name="tableName">The name of the table to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the table exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> TableExistsAsync(string tableName, CancellationToken cancellationToken = default) {
        ValidateTableName(tableName);

        try {
            await foreach (var table in _tableServiceClient.QueryAsync(filter: $"TableName eq '{tableName}'", cancellationToken: cancellationToken)) {
                if (table.Name == tableName)
                    return true;
            }

            return false;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to check if table '{tableName}' exists.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
