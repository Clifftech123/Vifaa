using Vifaa.KeyVault;

namespace Vifaa;

/// <summary>Adds Key Vault keys to a Vifaa registration.</summary>
public static class KeyVaultKeysBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IKeyVaultKeyClient"/> as a singleton. Only the first call counts. It connects with the settings from
    /// <paramref name="configure"/>, or with a <see cref="KeyClient"/> that is registered or made by <paramref name="factory"/>.
    /// An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the vault.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddKeyVaultKeys(this VifaaBuilder builder, Action<KeyVaultKeyOptions>? configure = null,
        Func<IServiceProvider, KeyClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        KeyVaultKeyOptions? options = null;
        if (configure != null) {
            options = new KeyVaultKeyOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<KeyClient, IKeyVaultKeyClient>(factory, KeyVaultKeyClient.FromClient,
            options == null ? null : (retry, credential) => new KeyVaultKeyClient(options, retry, credential),
            "Set VaultUri in AddKeyVaultKeys(options => ...), or register a KeyClient.");
    }
}
