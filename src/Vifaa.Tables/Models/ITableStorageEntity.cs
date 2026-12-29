namespace Vifaa.Tables.Models;

/// <summary>A row in a table. Implement this, or derive from <see cref="TableStorageEntity"/>.</summary>
public interface ITableStorageEntity {
    /// <summary>Groups entities. Entities in one partition can be changed together in a transaction.</summary>
    string PartitionKey { get; set; }

    /// <summary>Identifies the entity within its partition.</summary>
    string RowKey { get; set; }

    /// <summary>When the entity was last written. Azure sets it.</summary>
    DateTimeOffset? Timestamp { get; set; }

    /// <summary>The version of the stored entity. It is set when you read or save the entity.</summary>
    string? ETag { get; set; }
}
