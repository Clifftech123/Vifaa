using System.Text.RegularExpressions;

namespace Vifaa.KeyVault.Internal;

/// <summary>Checks names and versions. They become part of the request address.</summary>
internal static class KeyVaultNames {
    internal static void Require(string secretName, string? version) => Require(secretName, version, nameof(secretName));

    // Secrets, keys and certificates share the same naming rule.
    internal static void Require(string name, string? version, string parameterName) {
        Guard.NotBlank(name, parameterName);
        if (!Regex.IsMatch(name, @"\A[0-9a-zA-Z-]{1,127}\z"))
            throw new ArgumentException("Use up to 127 letters, numbers and hyphens.", parameterName);
        if (version != null && !Regex.IsMatch(version, @"\A[0-9a-zA-Z]{1,64}\z"))
            throw new ArgumentException("A version has only letters and numbers.", nameof(version));
    }

    internal static void RequireVaultUri(Uri? vaultUri) {
        if (vaultUri == null || !vaultUri.IsAbsoluteUri || vaultUri.Scheme != Uri.UriSchemeHttps ||
            vaultUri.UserInfo.Length != 0 || vaultUri.Query.Length != 0)
            throw new ArgumentException("Set VaultUri to the HTTPS address of the vault.");
    }

    // A backup is a blob the vault made. Empty input is a mistake, not a backup.
    internal static void RequireBackup(byte[] backup, string parameterName = "backup") {
        if (backup == null) throw new ArgumentNullException(parameterName);
        if (backup.Length == 0) throw new ArgumentException("The backup is empty.", parameterName);
    }
}
