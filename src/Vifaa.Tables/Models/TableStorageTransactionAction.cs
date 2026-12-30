namespace Vifaa.Tables.Models;

/// <summary>One change in a transaction.</summary>
public class TableStorageTransactionAction {
    /// <summary>Creates an action.</summary>
    /// <param name="actionType">What to do.</param>
    /// <param name="entity">The entity to do it to.</param>
    /// <param name="ifMatch">
    /// Optional. The version an update or delete expects. The entity's own ETag is used when this is not set.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="entity"/> is null.</exception>
    public TableStorageTransactionAction(TableStorageTransactionActionType actionType, ITableStorageEntity entity, string? ifMatch = null) {
        ActionType = actionType;
        Entity = entity ?? throw new ArgumentNullException(nameof(entity));
        IfMatch = ifMatch;
    }

    /// <summary>What to do.</summary>
    public TableStorageTransactionActionType ActionType { get; }

    /// <summary>The entity to do it to.</summary>
    public ITableStorageEntity Entity { get; }

    /// <summary>The version an update or delete expects.</summary>
    public string? IfMatch { get; }
}
