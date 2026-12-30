using Vifaa.KeyVault;

namespace Vifaa.Identity.Tests.Unit;

/// <summary>Setting up a sign-in. No credential is asked for a token here.</summary>
[Trait("Category", "Unit")]
public class RegistrationTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };

    private string ClientId => _faker.Random.Guid().ToString();

    private string ResourceId => $"/subscriptions/{_faker.Random.Guid()}/resourceGroups/{_faker.Internet.DomainWord()}" +
        $"/providers/Microsoft.ManagedIdentity/userAssignedIdentities/{_faker.Internet.DomainWord()}";

    /// <summary>The credential a client really got, through the same registration an application uses.</summary>
    private static TokenCredential CredentialOf(Action<VifaaBuilder> signIn) {
        var services = new ServiceCollection();
        var builder = services.AddVifaa().AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
        signIn(builder);
        using var provider = services.BuildServiceProvider();
        return HeldCredentials.Of(provider.GetRequiredService<IKeyVaultSecretClient>())[0];
    }

    [Fact]
    public void AManagedIdentityIsTheOnlyCredentialTried() {
        Assert.IsType<ManagedIdentityCredential>(CredentialOf(builder => builder.AddManagedIdentity()));
        Assert.IsType<ManagedIdentityCredential>(CredentialOf(builder => builder.AddManagedIdentity(options => options.ClientId = ClientId)));
        Assert.IsType<ManagedIdentityCredential>(CredentialOf(builder => builder.AddManagedIdentity(options => options.ResourceId = ResourceId)));
    }

    [Fact]
    public void ADeveloperSignInTriesDeveloperToolsOnly() {
        var credential = Assert.IsType<ChainedTokenCredential>(CredentialOf(builder => builder.AddDeveloperSignIn()));

        Assert.Equal(
            [typeof(ChainedTokenCredential), typeof(VisualStudioCredential), typeof(AzureCliCredential),
             typeof(AzurePowerShellCredential), typeof(AzureDeveloperCliCredential)],
            HeldCredentials.Of(credential).Select(held => held.GetType()));
    }

    [Fact]
    public void AnIdentityMustBeNamedInExactlyOneWay() {
        // A setting that is missing from the configuration must not become the system-assigned identity.
        Reject(_ => { });
        Reject(options => options.ClientId = null);
        Reject(options => options.ClientId = " ");
        Reject(options => (options.ClientId, options.ResourceId) = (ClientId, ResourceId));
    }

    [Theory]
    [InlineData("my-identity")]
    [InlineData("{11111111-1111-1111-1111-111111111111}")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("/subscriptions/x")]
    public void AClientIdMustBeAGuid(string clientId) => Reject(options => options.ClientId = clientId);

    [Theory]
    [InlineData("my-identity")]
    [InlineData("11111111-1111-1111-1111-111111111111")]
    [InlineData("/subscriptions/11111111-1111-1111-1111-111111111111")]
    [InlineData("/subscriptions/11111111-1111-1111-1111-111111111111/resourceGroups/app")]
    [InlineData("/subscriptions/11111111-1111-1111-1111-111111111111/resourceGroups/app/providers/Microsoft.KeyVault/vaults/contoso")]
    public void AResourceIdMustBeThatOfAManagedIdentity(string resourceId) => Reject(options => options.ResourceId = resourceId);

    [Fact]
    public void ASecondSignInIsRefused() {
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddVifaa().AddManagedIdentity().AddDeveloperSignIn());
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddVifaa().AddDeveloperSignIn().AddManagedIdentity());

        // Also when the application starts a second Vifaa registration.
        var services = new ServiceCollection();
        services.AddVifaa().AddManagedIdentity();
        Assert.Throws<InvalidOperationException>(() => services.AddVifaa().AddManagedIdentity(options => options.ClientId = ClientId));
    }

    [Fact]
    public void ABuilderIsRequired() {
        Assert.Throws<ArgumentNullException>(() => ((VifaaBuilder)null!).AddManagedIdentity());
        Assert.Throws<ArgumentNullException>(() => ((VifaaBuilder)null!).AddDeveloperSignIn());
    }

    [Fact]
    public void TheApplicationsOwnCredentialServiceIsLeftAlone() {
        var services = new ServiceCollection();
        services.AddVifaa().AddManagedIdentity();
        using var provider = services.BuildServiceProvider();

        // Anything else in the application that asks for a TokenCredential must not get this one by surprise.
        Assert.Null(provider.GetService<TokenCredential>());
    }

    private static void Reject(Action<ManagedIdentityOptions> configure) =>
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa().AddManagedIdentity(configure));
}
