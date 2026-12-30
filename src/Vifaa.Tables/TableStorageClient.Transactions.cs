namespace Vifaa.Tables;

public partial class TableStorageClient {
    /// <summary>
    /// The <see cref="SubmitTransactionAsync"/> operation applies several changes to one partition together:
    /// all of them succeed, or none does. Azure allows up to 100 in one transaction.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="actions">
    /// The changes. Every entity must have the same partition key.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is not valid, there are no actions, an action is <c>null</c>, or an update has no ETag.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task SubmitTransactionAsync(string tableName, IEnumerable<TableStorageTransactionAction> actions, CancellationToken cancellationToken = default) {
        var table = GetTable(tableName);
        if (actions == null) throw new ArgumentNullException(nameof(actions));
        var changes = actions.ToList();
        if (changes.Count == 0) throw new ArgumentException("A transaction needs at least one action.", nameof(actions));

        var batch = changes.Select(ToStoredAction).ToList();
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => table.SubmitTransactionAsync(batch, cancellationToken),
            $"Failed to submit a transaction to table '{tableName}'.", cancellationToken).ConfigureAwait(false);

        for (var i = 0; i < changes.Count; i++)
            if (changes[i].ActionType != TableStorageTransactionActionType.Delete)
                changes[i].Entity.ETag = response.Value[i].Headers.ETag?.ToString();
    }

    // The SDK's own conversion loses some value types, so each entity goes through ours.
    private static TableTransactionAction ToStoredAction(TableStorageTransactionAction action) {
        if (action == null) throw new ArgumentException("An action is null.", "actions");
        var entity = action.Entity;
        TableKeys.Require(entity);

        var (type, ifMatch) = action.ActionType switch {
            TableStorageTransactionActionType.Add => (TableTransactionActionType.Add, default(ETag)),
            TableStorageTransactionActionType.Upsert => (TableTransactionActionType.UpsertReplace, default(ETag)),
            TableStorageTransactionActionType.Update => (TableTransactionActionType.UpdateMerge, TableKeys.RequireETag(entity, action.IfMatch)),
            TableStorageTransactionActionType.Delete => (TableTransactionActionType.Delete, TableKeys.DeleteETag(entity, action.IfMatch)),
            _ => throw new ArgumentException($"Unknown action type {action.ActionType}.", "actions")
        };
        return new TableTransactionAction(type, TableEntityMapper.ToTableEntity(entity), ifMatch);
    }
}
