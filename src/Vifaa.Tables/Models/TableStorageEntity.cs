namespace Vifaa.Tables.Models;

/// <summary>A base class for entities. Derive from it and add your own properties.</summary>
public class TableStorageEntity : ITableStorageEntity {
    /// <inheritdoc/>
    public string PartitionKey { get; set; } = string.Empty;

    /// <inheritdoc/>
    public string RowKey { get; set; } = string.Empty;

    /// <inheritdoc/>
    public DateTimeOffset? Timestamp { get; set; }

    /// <inheritdoc/>
    public string? ETag { get; set; }

    /// <summary>Creates an entity with empty keys.</summary>
    public TableStorageEntity() {
    }

    /// <summary>Creates an entity with its keys.</summary>
    /// <param name="partitionKey">The partition key.</param>
    /// <param name="rowKey">The row key.</param>
    public TableStorageEntity(string partitionKey, string rowKey) {
        PartitionKey = partitionKey;
        RowKey = rowKey;
    }
}
