namespace Vifaa.CosmosDB.Models;

/// <summary>A partition key value. A string, number or boolean converts to it on its own.</summary>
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

    internal PartitionKey ToPartitionKey() => _value switch {
        string text => new PartitionKey(text),
        double number => new PartitionKey(number),
        bool flag => new PartitionKey(flag),
        _ => throw new ArgumentException("A partition key value is required.")
    };
}
