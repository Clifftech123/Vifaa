using System.Text;

namespace Vifaa.Blobs.Internal;

/// <summary>Encodes block names the way Azure requires, and decodes them back.</summary>
internal static class BlockIds {
    // Azure limits a block ID to 64 bytes before Base64 encoding.
    private const int MaxBytes = 64;

    internal static string Encode(string blockId, string paramName) {
        Guard.NotBlank(blockId, paramName);
        var bytes = Encoding.UTF8.GetBytes(blockId);
        if (bytes.Length > MaxBytes)
            throw new ArgumentException($"A block name has at most {MaxBytes} bytes.", paramName);
        return Convert.ToBase64String(bytes);
    }

    // Blocks written by other tools may not hold UTF-8 text, so those keep their encoded form.
    internal static string Decode(string encoded) {
        try {
            var text = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            return Encode(text, nameof(encoded)) == encoded ? text : encoded;
        }
        catch (FormatException) {
            return encoded;
        }
        catch (ArgumentException) {
            return encoded;
        }
    }
}
