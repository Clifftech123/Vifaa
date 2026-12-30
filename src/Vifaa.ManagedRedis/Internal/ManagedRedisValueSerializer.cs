using System.Text.Json;

namespace Vifaa.ManagedRedis.Internal;

/// <summary>Turns typed values into JSON and back.</summary>
internal static class ManagedRedisValueSerializer {
    private const string InvalidValueErrorCode = "InvalidValue";

    // The web defaults give camelCase names, as in the other Vifaa packages.
    private static readonly JsonSerializerOptions s_jsonOptions = new(JsonSerializerDefaults.Web);

    internal static byte[] Serialize<T>(T value) => JsonSerializer.SerializeToUtf8Bytes(value, s_jsonOptions);

    /// <summary>Reads a stored value. The message of the error does not contain the value.</summary>
    /// <exception cref="AzureServiceException">The stored value is not JSON for <typeparamref name="T"/>.</exception>
    internal static T Deserialize<T>(byte[] json) {
        try {
            return JsonSerializer.Deserialize<T>(json, s_jsonOptions)!;
        }
        catch (JsonException error) {
            throw new AzureServiceException(
                $"The cached value could not be read as {typeof(T).Name}.", InvalidValueErrorCode, null, error);
        }
    }

    internal static bool TryDeserialize<T>(byte[] json, out T value) {
        try {
            value = Deserialize<T>(json);
            return true;
        }
        catch (AzureServiceException) {
            value = default!;
            return false;
        }
    }
}
