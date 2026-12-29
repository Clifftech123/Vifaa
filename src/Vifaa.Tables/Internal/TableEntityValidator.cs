using ITableEntity = Vifaa.Tables.Models.ITableEntity;

namespace Vifaa.Tables.Internal;

/// <summary>Checks entities before they are sent to Azure.</summary>
internal static class TableEntityValidator {
    /// <summary>Requires an entity with both keys set.</summary>
    internal static void RequireKeys(ITableEntity entity) {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        Guard.NotBlank(entity.PartitionKey, nameof(entity.PartitionKey));
        Guard.NotBlank(entity.RowKey, nameof(entity.RowKey));
    }

    // A delete removes whatever version is there when neither the call nor the entity names one.
    internal static string DeleteETag(ITableEntity entity, string eTag) {
        if (!string.IsNullOrEmpty(eTag))
            return eTag;
        return string.IsNullOrEmpty(entity.ETag) ? "*" : entity.ETag;
    }

    // An update must say which version it replaces. Defaulting to "*" silently overwrote newer changes.
    internal static string RequireETag(ITableEntity entity, string eTag) {
        var expected = string.IsNullOrEmpty(eTag) ? entity.ETag : eTag;
        if (string.IsNullOrEmpty(expected))
            throw new ArgumentException("Read the entity first so it has an ETag, or pass \"*\" to overwrite any version.", nameof(eTag));
        return expected;
    }
}
