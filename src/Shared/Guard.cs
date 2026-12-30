#nullable disable

using System;
using System.Text.RegularExpressions;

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

    // Names become part of the request address. Without these checks a name such as "orders/messages"
    // reaches a different Azure operation, so a delete could remove the wrong thing.

    /// <summary>Requires a name that follows the Azure rules for queues, blob containers and file shares.</summary>
    internal static void ResourceName(string value, string name) {
        NotBlank(value, name);
        if (value.Length < 3 || value.Length > 63 || !Regex.IsMatch(value, @"\A[a-z0-9]+(-[a-z0-9]+)*\z"))
            throw new ArgumentException(
                "Use 3 to 63 lowercase letters, numbers and single hyphens, starting and ending with a letter or number.", name);
    }

    /// <summary>Requires a blob name that cannot climb out of its container.</summary>
    internal static void BlobName(string value, string name) {
        NotBlank(value, name);
        // The Azure SDK drops a leading or trailing slash, so "/a" and "a/" would silently mean "a".
        if (value[0] == '/' || value[0] == '\\' || value[value.Length - 1] == '/' || value[value.Length - 1] == '\\')
            throw new ArgumentException("A blob name cannot start or end with a slash.", name);
        foreach (var segment in value.Split('/', '\\'))
            if (segment == "." || segment == "..")
                throw new ArgumentException("A blob name cannot have '.' or '..' as a path segment.", name);
    }

    /// <summary>Requires a path inside a file share that cannot climb out of its directory or share.</summary>
    internal static void SharePath(string value, string name) {
        NotBlank(value, name);
        foreach (var segment in value.Split('/', '\\'))
            // Azure Files trims trailing dots, so "report." would silently mean "report".
            if (segment.Length == 0 || segment[segment.Length - 1] == '.')
                throw new ArgumentException("A path cannot have empty segments, or segments that end with a dot.", name);
    }

    /// <summary>Requires a name that follows the Azure rules for tables.</summary>
    internal static void TableName(string value, string name) {
        NotBlank(value, name);
        if (!Regex.IsMatch(value, @"\A[A-Za-z][A-Za-z0-9]{2,62}\z"))
            throw new ArgumentException("Use 3 to 63 letters and numbers, starting with a letter.", name);
    }

    /// <summary>Requires an identifier that stays a single part of the request address.</summary>
    internal static void Identifier(string value, string name) {
        NotBlank(value, name);
        if (value.IndexOfAny(new[] { '/', '\\', '?', '#' }) >= 0 || value == "." || value == "..")
            throw new ArgumentException("The value is not a valid identifier.", name);
    }
}
