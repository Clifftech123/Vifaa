using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Xml;

namespace Vifaa.Tables.Internal;

/// <summary>
/// Converts between the application's entities and the SDK's <see cref="TableEntity"/>. The SDK's own conversion
/// of custom classes drops some value types without an error, so Vifaa does it here.
/// </summary>
internal static class TableEntityMapper {
    /// <summary>Prepares an entity to be stored.</summary>
    internal static TableEntity ToTableEntity(ITableStorageEntity entity) {
        var stored = new TableEntity(entity.PartitionKey, entity.RowKey);
        foreach (var (property, name) in Properties(entity.GetType())) {
            var value = property.CanRead ? property.GetValue(entity) : null;
            if (value != null) stored[name] = ToStoredValue(value, name);
        }
        return stored;
    }

    /// <summary>Builds the application's entity from a stored one.</summary>
    internal static T ToEntity<T>(TableEntity stored) where T : class, ITableStorageEntity, new() {
        var entity = new T {
            PartitionKey = stored.PartitionKey,
            RowKey = stored.RowKey,
            Timestamp = stored.Timestamp,
            ETag = stored.ETag.ToString()
        };

        foreach (var (property, name) in Properties(typeof(T))) {
            if (!property.CanWrite) continue;
            // The old package ignored [DataMember(Name = ...)], so its rows use the property's own name.
            if (!stored.TryGetValue(name, out var value) && !stored.TryGetValue(property.Name, out value)) continue;
            if (value == null) continue;
            try {
                property.SetValue(entity, FromStoredValue(value, property.PropertyType));
            }
            catch (Exception error) when (error is InvalidCastException or FormatException or OverflowException or ArgumentException) {
                // Skipping the value would lose it for good the next time the entity is saved.
                throw new AzureStorageException(
                    $"Property '{property.Name}' of entity '{stored.RowKey}' cannot be read as {property.PropertyType.Name}.", error);
            }
        }
        return entity;
    }

    private static bool IsSystemProperty(string name) =>
        name is nameof(ITableStorageEntity.PartitionKey) or nameof(ITableStorageEntity.RowKey)
            or nameof(ITableStorageEntity.Timestamp) or nameof(ITableStorageEntity.ETag);

    // [IgnoreDataMember] and [DataMember(Name = ...)] work as they do in the Azure SDK.
    private static IEnumerable<(PropertyInfo Property, string Name)> Properties(Type type) =>
        from property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
        where property.GetIndexParameters().Length == 0 && !IsSystemProperty(property.Name)
            && property.GetCustomAttribute<IgnoreDataMemberAttribute>() == null
        select (property, property.GetCustomAttribute<DataMemberAttribute>()?.Name ?? property.Name);

    // Table Storage holds few types. Others are widened, or stored as text where a number would lose digits.
    private static object ToStoredValue(object value, string name) => value switch {
        string or bool or int or long or double or Guid or DateTimeOffset or byte[] => value,
        DateTime { Kind: DateTimeKind.Utc } moment => moment,
        DateTime { Kind: DateTimeKind.Local } moment => moment.ToUniversalTime(),
        DateTime => throw new ArgumentException($"Property '{name}' is a DateTime without a time zone. Use UTC or DateTimeOffset."),
        Enum member => member.ToString(),
        decimal number => number.ToString(CultureInfo.InvariantCulture),
        TimeSpan duration => duration.ToString("c"),
        BinaryData data => data.ToArray(),
        byte or sbyte or short or ushort => Convert.ToInt32(value, CultureInfo.InvariantCulture),
        uint number => (long)number,
        float number => (double)number,
        char letter => letter.ToString(),
        _ => throw new ArgumentException(
            $"Property '{name}' has type {value.GetType().Name}, which Table Storage cannot hold. Mark it [IgnoreDataMember] to leave it out.")
    };

    private static object FromStoredValue(object value, Type propertyType) {
        var type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        if (type.IsInstanceOfType(value))
            return value;
        if (type.IsEnum)
            return Enum.Parse(type, (string)value);
        if (type == typeof(BinaryData) && value is byte[] bytes)
            return BinaryData.FromBytes(bytes);
        // The Azure SDK writes durations as "PT1H30M"; Vifaa writes "01:30:00". Both can be read.
        if (type == typeof(TimeSpan) && value is string text)
            return TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out var duration) ? duration : XmlConvert.ToTimeSpan(text);
        if (value is DateTimeOffset moment && type == typeof(DateTime))
            return moment.UtcDateTime;

        var converted = Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
        // Refuse a conversion that changes the number, such as 2.7 read as a whole number.
        if (value is double or long && !IsSameNumber(converted, value))
            throw new InvalidCastException($"{value} does not fit in {type.Name}.");
        return converted;
    }

    private static bool IsSameNumber(object converted, object stored) {
        // A float saved as 0.1 comes back as the double 0.1, which is the same float but not the same double.
        if (converted is float single && stored is double number)
            return double.Parse(single.ToString("R", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture).Equals(number)
                || ((double)single).Equals(number);
        return Convert.ChangeType(converted, stored.GetType(), CultureInfo.InvariantCulture).Equals(stored);
    }
}
