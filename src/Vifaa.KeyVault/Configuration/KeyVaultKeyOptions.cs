namespace Vifaa.KeyVault;

/// <summary>How to reach the key vault or Managed HSM that <see cref="IKeyVaultKeyClient"/> uses.</summary>
public class KeyVaultKeyOptions {
    /// <summary>
    /// The address of the vault or Managed HSM, such as <c>https://contoso.vault.azure.net</c>. The application signs
    /// in with <c>DefaultAzureCredential</c>, unless <c>Vifaa.Identity</c> sets up another credential.
    /// </summary>
    public Uri? VaultUri { get; set; }

    /// <summary>The <see cref="Validate"/> operation checks that the address is a plain HTTPS address.</summary>
    /// <exception cref="ArgumentException">The address is missing or not valid.</exception>
    public void Validate() => KeyVaultNames.RequireVaultUri(VaultUri);
}
