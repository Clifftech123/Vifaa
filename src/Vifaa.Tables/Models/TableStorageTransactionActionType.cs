namespace Vifaa.Tables.Models;

/// <summary>What a transaction does with one entity.</summary>
public enum TableStorageTransactionActionType {
    /// <summary>Adds a new entity. The transaction fails if it exists.</summary>
    Add,

    /// <summary>Merges changes into an entity that has not changed since it was read.</summary>
    Update,

    /// <summary>Adds the entity, or replaces the stored one.</summary>
    Upsert,

    /// <summary>Deletes the entity.</summary>
    Delete
}
