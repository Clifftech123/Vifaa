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
    /// Converts a custom ITableEntity to Azure's TableEntity for SDK operations.
    /// Uses reflection to copy properties, excluding system properties (PartitionKey, RowKey, Timestamp, ETag).
    /// </summary>
    private static Azure.Data.Tables.TableEntity ConvertToTableEntity(Azlume.Core.Domain.Models.ITableEntity entity) {
        var tableEntity = new Azure.Data.Tables.TableEntity(entity.PartitionKey, entity.RowKey);

        // Copy properties using reflection
        var properties = entity.GetType().GetProperties()
            .Where(p => p.Name != nameof(Azlume.Core.Domain.Models.ITableEntity.PartitionKey) &&
                       p.Name != nameof(Azlume.Core.Domain.Models.ITableEntity.RowKey) &&
                       p.Name != nameof(Azlume.Core.Domain.Models.ITableEntity.Timestamp) &&
                       p.Name != nameof(Azlume.Core.Domain.Models.ITableEntity.ETag) &&
                       p.CanRead);

        foreach (var prop in properties) {
            var value = prop.GetValue(entity);
            if (value != null) {
                tableEntity[prop.Name] = value;
            }
        }

        if (!string.IsNullOrEmpty(entity.ETag)) {
            tableEntity.ETag = new ETag(entity.ETag);
        }

        return tableEntity;
    }

    /// <summary>
    /// Converts Azure's TableEntity to a custom ITableEntity type.
    /// Uses reflection to map properties and handles type conversions including enums.
    /// </summary>
    private static T ConvertFromTableEntity<T>(Azure.Data.Tables.TableEntity tableEntity) where T : class, Azlume.Core.Domain.Models.ITableEntity, new() {
        var entity = new T {
            PartitionKey = tableEntity.PartitionKey,
            RowKey = tableEntity.RowKey,
            Timestamp = tableEntity.Timestamp,
            ETag = tableEntity.ETag.ToString()
        };

        // Copy properties using reflection
        var properties = typeof(T).GetProperties()
            .Where(p => p.Name != nameof(Azlume.Core.Domain.Models.ITableEntity.PartitionKey) &&
                       p.Name != nameof(Azlume.Core.Domain.Models.ITableEntity.RowKey) &&
                       p.Name != nameof(Azlume.Core.Domain.Models.ITableEntity.Timestamp) &&
                       p.Name != nameof(Azlume.Core.Domain.Models.ITableEntity.ETag) &&
                       p.CanWrite);

        foreach (var prop in properties) {
            if (tableEntity.TryGetValue(prop.Name, out var value)) {
                try {
                    // Handle type conversion
                    if (value != null && prop.PropertyType != value.GetType()) {
                        if (prop.PropertyType.IsEnum) {
                            value = Enum.Parse(prop.PropertyType, value.ToString());
                        }
                        else {
                            value = Convert.ChangeType(value, prop.PropertyType);
                        }
                    }

                    prop.SetValue(entity, value);
                }
                catch {
                    // Ignore conversion errors for incompatible properties
                }
            }
        }

        return entity;
    }
}
