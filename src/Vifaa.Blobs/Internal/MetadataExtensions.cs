namespace Vifaa.Blobs.Internal;

/// <summary>Azure treats metadata keys as case-insensitive, so Vifaa's dictionaries do too.</summary>
internal static class MetadataExtensions {
    /// <summary>Copies metadata into a dictionary that ignores the case of keys. Null becomes empty.</summary>
    internal static IDictionary<string, string> ToCaseInsensitiveDictionary(this IDictionary<string, string>? metadata) {
        var copy = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (metadata != null) {
            foreach (var entry in metadata) copy[entry.Key] = entry.Value;
        }
        return copy;
    }
}
