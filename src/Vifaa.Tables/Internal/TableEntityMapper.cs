using System;
using System.Linq;
using Azure;
using ITableEntity = Vifaa.Tables.Models.ITableEntity;

namespace Vifaa.Tables.Internal;

/// <summary>Copies values between your entities and Azure SDK table entities.</summary>
internal static class TableEntityMapper {
    /// <summary>
    /// Converts a custom ITableEntity to Azure's TableEntity for SDK operations.
    /// Uses reflection to copy properties, excluding system properties (PartitionKey, RowKey, Timestamp, ETag).
    /// </summary>
    internal static Azure.Data.Tables.TableEntity ToAzureEntity(ITableEntity entity) {
        var tableEntity = new Azure.Data.Tables.TableEntity(entity.PartitionKey, entity.RowKey);

        // Copy properties using reflection
        var properties = entity.GetType().GetProperties()
            .Where(property => property.Name != nameof(ITableEntity.PartitionKey) &&
                       property.Name != nameof(ITableEntity.RowKey) &&
                       property.Name != nameof(ITableEntity.Timestamp) &&
                       property.Name != nameof(ITableEntity.ETag) &&
                       property.CanRead);

        foreach (var property in properties) {
            var value = property.GetValue(entity);
            if (value != null) {
                tableEntity[property.Name] = value;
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
    internal static T FromAzureEntity<T>(Azure.Data.Tables.TableEntity tableEntity) where T : class, ITableEntity, new() {
        var entity = new T {
            PartitionKey = tableEntity.PartitionKey,
            RowKey = tableEntity.RowKey,
            Timestamp = tableEntity.Timestamp,
            ETag = tableEntity.ETag.ToString()
        };

        // Copy properties using reflection
        var properties = typeof(T).GetProperties()
            .Where(property => property.Name != nameof(ITableEntity.PartitionKey) &&
                       property.Name != nameof(ITableEntity.RowKey) &&
                       property.Name != nameof(ITableEntity.Timestamp) &&
                       property.Name != nameof(ITableEntity.ETag) &&
                       property.CanWrite);

        foreach (var property in properties) {
            if (tableEntity.TryGetValue(property.Name, out var value)) {
                try {
                    // Handle type conversion
                    if (value != null && property.PropertyType != value.GetType()) {
                        if (property.PropertyType.IsEnum) {
                            value = Enum.Parse(property.PropertyType, value.ToString());
                        }
                        else {
                            value = Convert.ChangeType(value, property.PropertyType);
                        }
                    }

                    property.SetValue(entity, value);
                }
                catch {
                    // Ignore conversion errors for incompatible properties
                }
            }
        }

        return entity;
    }
}
