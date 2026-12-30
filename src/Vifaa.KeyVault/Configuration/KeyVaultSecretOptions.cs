namespace Vifaa.KeyVault;

/// <summary>How to reach a key vault.</summary>
public class KeyVaultSecretOptions {
    /// <summary>
    /// The address of the vault, such as <c>https://contoso.vault.azure.net</c>. The application signs in with
    /// <c>DefaultAzureCredential</c>, which uses managed identity in Azure, unless
    /// <c>Vifaa.Identity</c> sets up another credential.
    /// </summary>
    public Uri? VaultUri { get; set; }

    /// <summary>The <see cref="Validate"/> operation checks that the address is a plain HTTPS address.</summary>
    /// <exception cref="ArgumentException">The address is missing or not valid.</exception>
    public void Validate() {
        if (VaultUri == null || !VaultUri.IsAbsoluteUri || VaultUri.Scheme != Uri.UriSchemeHttps ||
            VaultUri.UserInfo.Length != 0 || VaultUri.Query.Length != 0)
            throw new ArgumentException("Set VaultUri to the HTTPS address of the vault.");
    }
}
