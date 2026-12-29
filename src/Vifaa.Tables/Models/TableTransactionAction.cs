namespace Vifaa.Tables.Models;

/// <summary>
/// Represents an action in a table batch transaction
/// </summary>
public class TableTransactionAction {
    /// <summary>
    /// Type of action to perform
    /// </summary>
    public TableTransactionActionType ActionType { get; set; }

    /// <summary>
    /// Entity to perform the action on
    /// </summary>
    public ITableEntity Entity { get; set; }

    /// <summary>
    /// The version the action expects (optional). When null, the entity's own ETag is used. A delete without either removes any version; an update without either is an error.
    /// </summary>
    public string ETag { get; set; }

    /// <summary>
    /// Creates a new insert action
    /// </summary>
    public static TableTransactionAction Insert(ITableEntity entity) {
        return new TableTransactionAction {
            ActionType = TableTransactionActionType.Insert,
            Entity = entity
        };
    }

    /// <summary>
    /// Creates a new upsert (insert or replace) action
    /// </summary>
    public static TableTransactionAction Upsert(ITableEntity entity) {
        return new TableTransactionAction {
            ActionType = TableTransactionActionType.Upsert,
            Entity = entity
        };
    }

    /// <summary>
    /// Creates a new update action
    /// </summary>
    public static TableTransactionAction Update(ITableEntity entity, string eTag = null) {
        return new TableTransactionAction {
            ActionType = TableTransactionActionType.Update,
            Entity = entity,
            ETag = eTag
        };
    }

    /// <summary>
    /// Creates a new delete action
    /// </summary>
    public static TableTransactionAction Delete(ITableEntity entity, string eTag = null) {
        return new TableTransactionAction {
            ActionType = TableTransactionActionType.Delete,
            Entity = entity,
            ETag = eTag
        };
    }
}

/// <summary>
/// Types of table transaction actions
/// </summary>
public enum TableTransactionActionType {
    /// <summary>Create a new entity.</summary>
    Insert,
    /// <summary>Merge changes into an existing entity.</summary>
    Update,
    /// <summary>Insert or replace an entity.</summary>
    Upsert,
    /// <summary>Remove an entity.</summary>
    Delete
}
