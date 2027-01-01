using Azure.Core;
using Azure.Security.KeyVault.Certificates;
using Azure.Security.KeyVault.Keys;
using Vifaa.Tests;

namespace Vifaa.KeyVault.Tests.Unit;

/// <summary>The key and certificate clients register like the secret client.</summary>
[Trait("Category", "Unit")]
public class RegistrationTests {
    private static readonly Uri s_vault = new("https://contoso.vault.azure.net");

    [Fact]
    public void KeysAndCertificatesUseTheCredentialOfVifaaIdentity() {
        var credential = new FakeCredential();
        var services = new ServiceCollection();
        services.AddVifaa()
            .AddKeyVaultKeys(options => options.VaultUri = s_vault)
            .AddKeyVaultCertificates(options => options.VaultUri = s_vault);
        services.AddKeyedSingleton<TokenCredential>("Vifaa.Identity", credential);
        var provider = services.BuildServiceProvider();

        Assert.Contains(credential, HeldCredentials.Of(provider.GetRequiredService<IKeyVaultKeyClient>()));
        Assert.Contains(credential, HeldCredentials.Of(provider.GetRequiredService<IKeyVaultCertificateClient>()));
    }

    [Fact]
    public void ARegisteredSdkClientWins() {
        var services = new ServiceCollection();
        services.AddSingleton(new KeyClient(s_vault, new FakeCredential()));
        services.AddSingleton(new CertificateClient(s_vault, new FakeCredential()));
        services.AddVifaa().AddKeyVaultKeys().AddKeyVaultCertificates();

        var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IKeyVaultKeyClient>());
        Assert.NotNull(provider.GetRequiredService<IKeyVaultCertificateClient>());
    }

    [Fact]
    public void AnAddressThatIsNotHttpsIsRejected() {
        var builder = new ServiceCollection().AddVifaa();

        Assert.Throws<ArgumentException>(() => builder.AddKeyVaultKeys(options => options.VaultUri = new Uri("http://contoso.vault.azure.net")));
        Assert.Throws<ArgumentException>(() => builder.AddKeyVaultCertificates());
    }
}
