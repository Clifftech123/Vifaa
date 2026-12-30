namespace Vifaa.ManagedRedis.Models;

/// <summary>
/// The outcome of a cache read. It tells a key that is not in the cache from a stored <c>null</c>, zero or
/// <c>false</c>.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
public readonly struct ManagedRedisCacheResult<T> {
    private readonly T _value;

    /// <summary>
    /// Creates the result of a read that found a value. The default value of this type is a read that found none.
    /// </summary>
    /// <param name="value">The value that was found. It may be <c>null</c>.</param>
    public ManagedRedisCacheResult(T value) {
        _value = value;
        HasValue = true;
    }

    /// <summary>Whether the key was in the cache.</summary>
    public bool HasValue { get; }

    /// <summary>The stored value. Check <see cref="HasValue"/> first.</summary>
    /// <exception cref="InvalidOperationException">The key was not in the cache.</exception>
    public T Value => HasValue ? _value : throw new InvalidOperationException("The key was not in the cache. Check HasValue first.");

    /// <summary>
    /// The <see cref="GetValueOrDefault()"/> operation returns the stored value, or the default value of
    /// <typeparamref name="T"/> if the key was not in the cache.
    /// </summary>
    /// <returns>
    /// The stored value, or the default value of <typeparamref name="T"/>.
    /// </returns>
    public T? GetValueOrDefault() => _value;

    /// <summary>Returns whether a value was found, never the value itself.</summary>
    /// <returns>A description that is safe to log.</returns>
    public override string ToString() => HasValue ? "Found (value hidden)" : "Not found";
}
