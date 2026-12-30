using Microsoft.Extensions.DependencyInjection;
using Azure.Security.KeyVault.Secrets;
using Vifaa.KeyVault;

namespace Vifaa;

/// <summary>Adds Key Vault secrets to a Vifaa registration.</summary>
public static class KeyVaultSecretsBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IKeyVaultSecretClient"/> as a singleton. Only the first call counts; a later one is ignored. It connects with the settings from
    /// <paramref name="configure"/>, or with an Azure SDK client that is registered or made by
    /// <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the service.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddKeyVaultSecrets(this VifaaBuilder builder, Action<KeyVaultSecretOptions>? configure = null,
        Func<IServiceProvider, SecretClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        KeyVaultSecretOptions? options = null;
        if (configure != null) {
            options = new KeyVaultSecretOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<SecretClient, IKeyVaultSecretClient>(factory, KeyVaultSecretClient.FromClient,
            options == null ? null : (retry, credential) => new KeyVaultSecretClient(options, retry, credential),
            "Set VaultUri in AddKeyVaultSecrets(options => ...), or register a SecretClient.");
    }
}
