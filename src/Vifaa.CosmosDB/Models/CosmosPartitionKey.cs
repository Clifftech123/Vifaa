namespace Vifaa.CosmosDB.Models;

/// <summary>
/// A partition key value. A string, number or boolean converts to it on its own. For a container with a
/// hierarchical partition key, use <see cref="Hierarchical"/>.
/// </summary>
public readonly struct CosmosPartitionKey {
    private readonly object _value;

    private CosmosPartitionKey(object value) => _value = value;

    /// <summary>Creates a key from a string.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator CosmosPartitionKey(string value) =>
        new(value ?? throw new ArgumentNullException(nameof(value)));

    /// <summary>Creates a key from a number.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator CosmosPartitionKey(double value) => new(value);

    /// <summary>Creates a key from a boolean.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator CosmosPartitionKey(bool value) => new(value);

    /// <summary>
    /// The <see cref="Hierarchical"/> operation creates the key of a container with a hierarchical partition key,
    /// with one value for each level, from the top, such as the tenant and then the user.
    /// </summary>
    /// <param name="values">Up to three strings, numbers or booleans. A prefix of the levels is enough for a query.</param>
    /// <returns>A <see cref="CosmosPartitionKey"/> with the values.</returns>
    /// <exception cref="ArgumentException">There are no values or more than three, or one is not a string, number or boolean.</exception>
    public static CosmosPartitionKey Hierarchical(params object[] values) {
        if (values == null || values.Length == 0 || values.Length > 3)
            throw new ArgumentException("Give one to three values, one for each level of the key.", nameof(values));
        var copy = new object[values.Length];
        for (var i = 0; i < values.Length; i++)
            copy[i] = values[i] switch {
                string text => text,
                bool flag => flag,
                IConvertible number when number is not string => Convert.ToDouble(number, System.Globalization.CultureInfo.InvariantCulture),
                _ => throw new ArgumentException("Each value is a string, number or boolean.", nameof(values))
            };
        return new CosmosPartitionKey(copy);
    }

    internal PartitionKey ToPartitionKey() => _value switch {
        string text => new PartitionKey(text),
        double number => new PartitionKey(number),
        bool flag => new PartitionKey(flag),
        object[] levels => levels.Aggregate(new PartitionKeyBuilder(), static (builder, level) => level switch {
            string text => builder.Add(text),
            bool flag => builder.Add(flag),
            _ => builder.Add((double)level)
        }).Build(),
        _ => throw new ArgumentException("A partition key value is required.")
    };
}
