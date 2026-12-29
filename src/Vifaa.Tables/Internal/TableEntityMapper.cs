using System.Globalization;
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
                // Table Storage has no enum, decimal or duration type. They are stored as text, which loses
                // nothing. BinaryData is stored as bytes.
                tableEntity[property.Name] = value switch {
                    Enum name => name.ToString(),
                    decimal number => number.ToString(CultureInfo.InvariantCulture),
                    TimeSpan duration => duration.ToString("c"),
                    BinaryData data => data.ToArray(),
                    _ => value
                };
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
                    property.SetValue(entity, ConvertValue(value, property.PropertyType));
                }
                catch (Exception error) when (error is InvalidCastException or FormatException or OverflowException or ArgumentException) {
                    // Skipping the value would lose it for good the next time the entity is saved.
                    throw new AzureStorageException(
                        $"Property '{property.Name}' of entity '{tableEntity.RowKey}' cannot be read as {property.PropertyType.Name}.", error);
                }
            }
        }

        return entity;
    }

    private static object ConvertValue(object value, Type propertyType) {
        var type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        if (value == null || type.IsInstanceOfType(value))
            return value;
        if (type.IsEnum)
            return Enum.Parse(type, value.ToString());
        if (type == typeof(BinaryData) && value is byte[] bytes)
            return BinaryData.FromBytes(bytes);
        if (type == typeof(TimeSpan) && value is string text)
            return TimeSpan.Parse(text, CultureInfo.InvariantCulture);
        if (value is DateTimeOffset moment && type == typeof(DateTime))
            return moment.UtcDateTime;
        return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
    }
}
