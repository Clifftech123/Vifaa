#nullable disable

using System;

namespace Vifaa;

/// <summary>Argument checks used by every package.</summary>
internal static class Guard {
    /// <summary>Requires text that is not null, empty or white space.</summary>
    internal static void NotBlank(string value, string name) {
        if (value == null)
            throw new ArgumentNullException(name);
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("A non-empty value is required.", name);
    }
}
