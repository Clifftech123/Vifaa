using System;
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
}
