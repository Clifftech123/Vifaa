using Azure.Core;
using Microsoft.Extensions.DependencyInjection;
using Vifaa.Tests;

namespace Vifaa.DataLake.Tests.Unit;

/// <summary>Signing in with an identity: an account name, no secret, and a credential from Vifaa.Identity.</summary>
[Trait("Category", "Unit")]
public class CredentialTests {
    private static IDataLakeStorageClient Resolve(Action<VifaaOptions> configure, TokenCredential credential) {
        var services = new ServiceCollection();
        // The key is the contract with Vifaa.Identity, so it is spelled out.
        services.AddKeyedSingleton("Vifaa.Identity", credential);
        services.AddVifaa(configure).AddDataLakeStorage();
        // Not disposed: the client is still used after this returns.
        return services.BuildServiceProvider().GetRequiredService<IDataLakeStorageClient>();
    }

    [Fact]
    public async Task AnAccountNameSignsInWithTheCredential() {
        var credential = new FakeCredential();
        var client = Resolve(options => options.Storage.AccountName = "contoso", credential);

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => client.FileExistsAsync("sales", "a.csv"));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
        Assert.Contains("https://storage.azure.com/.default", credential.Scopes);
    }

    [Fact]
    public void ASecretWinsOverTheCredential() {
        var client = Resolve(options => options.Storage = StorageOptions.CreateFromSasToken("contoso", "synthetic"), new FakeCredential());

        Assert.Empty(HeldCredentials.Of(client));
    }

    [Fact]
    public void AnAccountNameAloneStillFailsAtStartup() {
        var services = new ServiceCollection();
        // A credential the application registered for itself does not count.
        services.AddSingleton<TokenCredential>(new FakeCredential());
        services.AddKeyedSingleton<TokenCredential>(KeyedService.AnyKey, new FakeCredential());

        var error = Assert.Throws<ArgumentException>(
            () => services.AddVifaa(options => options.Storage.AccountName = "contoso").AddDataLakeStorage());

        Assert.Contains("AddManagedIdentity()", error.Message);
    }

    [Fact]
    public void AWrongAccountNameFailsAtStartup() =>
        Assert.Throws<ArgumentException>(() => Resolve(options => options.Storage.AccountName = "contoso.example.com/", new FakeCredential()));
}
