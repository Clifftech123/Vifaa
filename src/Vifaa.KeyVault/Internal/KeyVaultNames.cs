using System.Text.RegularExpressions;

namespace Vifaa.KeyVault.Internal;

/// <summary>Checks names and versions. They become part of the request address.</summary>
internal static class KeyVaultNames {
    internal static void Require(string secretName, string? version) {
        Guard.NotBlank(secretName, nameof(secretName));
        if (!Regex.IsMatch(secretName, @"\A[0-9a-zA-Z-]{1,127}\z"))
            throw new ArgumentException("Use up to 127 letters, numbers and hyphens.", nameof(secretName));
        if (version != null && !Regex.IsMatch(version, @"\A[0-9a-zA-Z]{1,64}\z"))
            throw new ArgumentException("A version has only letters and numbers.", nameof(version));
    }
}
