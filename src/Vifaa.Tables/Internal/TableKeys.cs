namespace Vifaa.Tables.Internal;

/// <summary>Checks the keys and versions of entities.</summary>
internal static class TableKeys {
    /// <summary>Requires an entity with both keys. Azure allows a key to be empty.</summary>
    internal static void Require(ITableStorageEntity entity) {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        Require(entity.PartitionKey, entity.RowKey);
    }

    /// <summary>Requires both keys.</summary>
    internal static void Require(string partitionKey, string rowKey) {
        if (partitionKey == null) throw new ArgumentNullException(nameof(partitionKey));
        if (rowKey == null) throw new ArgumentNullException(nameof(rowKey));
    }

    /// <summary>Converts an optional version to the SDK's type. Not set means any version.</summary>
    internal static ETag ToETag(string? value) => string.IsNullOrEmpty(value) ? default : new ETag(value);

    /// <summary>An update must say which version it replaces, so that newer changes are not overwritten by mistake.</summary>
    internal static ETag RequireETag(ITableStorageEntity entity, string? ifMatch) {
        var expected = ToETag(string.IsNullOrEmpty(ifMatch) ? entity.ETag : ifMatch);
        if (expected == default)
            throw new ArgumentException("Read the entity first so it has an ETag, or pass \"*\" to overwrite any version.", nameof(ifMatch));
        return expected;
    }

    /// <summary>A delete removes whatever version is there when neither the action nor the entity names one.</summary>
    internal static ETag DeleteETag(ITableStorageEntity entity, string? ifMatch) {
        var expected = ToETag(string.IsNullOrEmpty(ifMatch) ? entity.ETag : ifMatch);
        return expected == default ? ETag.All : expected;
    }
}
