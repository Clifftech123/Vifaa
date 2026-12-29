using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using Azlume.Core;
using Azlume.Core.Domain.Abstractions;
using Azlume.Core.Domain.Models;
using AzureTableEntity = Azure.Data.Tables.TableEntity;
using CustomITableEntity = Azlume.Core.Domain.Models.ITableEntity;

namespace Azlume.Tables;

public partial class TableClient {
    /// <summary>
    /// Validates that a table name is not null or empty.
    /// </summary>
    private static void ValidateTableName(string tableName) {
        if (string.IsNullOrWhiteSpace(tableName))
            throw new ArgumentNullException(nameof(tableName), "Table name cannot be null or empty.");
    }

    /// <summary>
    /// Validates that an entity and its keys are not null or empty.
    /// </summary>
    private static void ValidateEntity(Azlume.Core.Domain.Models.ITableEntity entity) {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        ValidateKey(entity.PartitionKey, nameof(entity.PartitionKey));
        ValidateKey(entity.RowKey, nameof(entity.RowKey));
    }

    /// <summary>
    /// Validates that a key (PartitionKey or RowKey) is not null or empty.
    /// </summary>
    private static void ValidateKey(string key, string paramName) {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentNullException(paramName, $"{paramName} cannot be null or empty.");
    }
}
