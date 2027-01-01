using Vifaa.KeyVault;

namespace Vifaa;

/// <summary>Adds Key Vault certificates to a Vifaa registration.</summary>
public static class KeyVaultCertificatesBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IKeyVaultCertificateClient"/> as a singleton. Only the first call counts. It connects with the settings from
    /// <paramref name="configure"/>, or with a <see cref="CertificateClient"/> that is registered or made by <paramref name="factory"/>.
    /// An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the vault.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddKeyVaultCertificates(this VifaaBuilder builder, Action<KeyVaultCertificateOptions>? configure = null,
        Func<IServiceProvider, CertificateClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        KeyVaultCertificateOptions? options = null;
        if (configure != null) {
            options = new KeyVaultCertificateOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<CertificateClient, IKeyVaultCertificateClient>(factory, KeyVaultCertificateClient.FromClient,
            options == null ? null : (retry, credential) => new KeyVaultCertificateClient(options, retry, credential),
            "Set VaultUri in AddKeyVaultCertificates(options => ...), or register a CertificateClient.");
    }
}
