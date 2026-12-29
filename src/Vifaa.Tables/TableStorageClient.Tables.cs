namespace Vifaa.Tables;

public partial class TableStorageClient {
    /// <summary>
    /// The <see cref="GetTablesAsync"/> operation returns an async sequence of the names of the tables in the
    /// storage account. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the table names.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    public IAsyncEnumerable<string> GetTablesAsync(CancellationToken cancellationToken = default) =>
        StorageRequestExecutor.StreamAsync(
            _serviceClient.QueryAsync(cancellationToken: cancellationToken),
            table => table.Name,
            "Failed to list tables.",
            cancellationToken);

    /// <summary>
    /// The <see cref="CreateTableIfNotExistsAsync"/> operation creates a table, if it does not already exist.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the table was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> CreateTableIfNotExistsAsync(string tableName, CancellationToken cancellationToken = default) {
        Guard.TableName(tableName, nameof(tableName));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.CreateTableIfNotExistsAsync(tableName, cancellationToken),
            $"Failed to create table '{tableName}'.", cancellationToken).ConfigureAwait(false);
        // The SDK returns a response either way; an existing table is reported as 409.
        return response != null && response.GetRawResponse().Status != 409;
    }

    /// <summary>
    /// The <see cref="DeleteTableAsync"/> operation deletes a table and every entity in it, if the table
    /// exists.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the table was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> DeleteTableAsync(string tableName, CancellationToken cancellationToken = default) {
        Guard.TableName(tableName, nameof(tableName));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.DeleteTableAsync(tableName, cancellationToken),
            $"Failed to delete table '{tableName}'.", cancellationToken).ConfigureAwait(false);
        // The SDK does not throw for a missing table; it returns the 404 response.
        return response.Status != 404;
    }

    /// <summary>
    /// The <see cref="TableExistsAsync"/> operation checks whether a table exists in the storage account.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the table exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> TableExistsAsync(string tableName, CancellationToken cancellationToken = default) {
        Guard.TableName(tableName, nameof(tableName));
        var filter = TableClient.CreateQueryFilter($"TableName eq {tableName}");
        var matches = StorageRequestExecutor.StreamAsync(
            _serviceClient.QueryAsync(filter, cancellationToken: cancellationToken),
            table => table.Name,
            $"Failed to check whether table '{tableName}' exists.",
            cancellationToken);
        await foreach (var _ in matches.ConfigureAwait(false))
            return true;
        return false;
    }
}
