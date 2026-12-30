using Azure.Messaging.WebPubSub;

namespace Vifaa.WebPubSub.Tests.Unit;

[Trait("Category", "Unit")]
public class RegistrationTests {
    private static IWebPubSubMessagingClient Resolve(Action<VifaaBuilder> register,
        Action<IServiceCollection>? before = null, VifaaRetryOptions? retry = null) {
        var services = new ServiceCollection();
        before?.Invoke(services);
        register(retry == null ? services.AddVifaa() : services.AddVifaa(options => options.Retry = retry));
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IWebPubSubMessagingClient>();
        Assert.Same(client, provider.GetRequiredService<IWebPubSubMessagingClient>());
        return client;
    }

    [Fact]
    public void AConnectionStringOrAnEndpointWorks() {
        Assert.NotNull(Resolve(builder => builder.AddWebPubSubMessaging(options => {
            options.ConnectionString = FakeWebPubSub.ConnectionString;
            options.HubName = "chat";
        })));
        Assert.NotNull(Resolve(builder => builder.AddWebPubSubMessaging(options => {
            options.Endpoint = new Uri("https://contoso.webpubsub.azure.com");
            options.HubName = "chat_2";
        })));
        Assert.NotNull(Resolve(builder => builder.AddWebPubSubMessaging(options => {
            options.ConnectionString = "Endpoint=http://localhost;Port=8080;AccessKey=" + FakeWebPubSub.Key;
            options.HubName = "chat";
        })));
    }

    [Fact]
    public void AnSdkClientCanBeRegisteredOrMadeByAFactory() {
        var sdk = new WebPubSubServiceClient(FakeWebPubSub.ConnectionString, "chat");

        Assert.NotNull(Resolve(builder => builder.AddWebPubSubMessaging(), services => services.AddSingleton(sdk)));
        Assert.NotNull(Resolve(builder => builder.AddWebPubSubMessaging(factory: _ => sdk)));
        Assert.Throws<ArgumentNullException>(() => WebPubSubMessagingClient.FromClient(null!));
    }

    [Theory]
    [InlineData(null, null, "chat")]
    [InlineData(FakeWebPubSub.ConnectionString, "https://contoso.webpubsub.azure.com", "chat")]
    [InlineData(FakeWebPubSub.ConnectionString, null, null)]
    [InlineData(FakeWebPubSub.ConnectionString, null, "1chat")]
    [InlineData(FakeWebPubSub.ConnectionString, null, "chat/other")]
    [InlineData(FakeWebPubSub.ConnectionString, null, "..")]
    [InlineData(null, "http://contoso.webpubsub.azure.com", "chat")]
    [InlineData(null, "https://user@contoso.webpubsub.azure.com", "chat")]
    [InlineData(null, "https://contoso.webpubsub.azure.com?x=1", "chat")]
    [InlineData("AccessKey=secretvalue", null, "chat")]
    [InlineData("Endpoint=https://contoso.webpubsub.azure.com", null, "chat")]
    [InlineData("Endpoint=not an address;AccessKey=secretvalue", null, "chat")]
    [InlineData("Endpoint=https://contoso.webpubsub.azure.com;AccessKey=", null, "chat")]
    [InlineData("Endpoint=https://contoso.webpubsub.azure.com;Port=x;AccessKey=secretvalue", null, "chat")]
    [InlineData("Endpoint=http://contoso.webpubsub.azure.com;AccessKey=secretvalue", null, "chat")]
    public void WrongSettingsFailAtRegistration(string? connectionString, string? endpoint, string? hub) {
        var error = Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa().AddWebPubSubMessaging(options => {
            options.ConnectionString = connectionString;
            options.Endpoint = endpoint == null ? null : new Uri(endpoint);
            options.HubName = hub;
        }));

        Assert.DoesNotContain("secretvalue", error.ToString());
        Assert.DoesNotContain(FakeWebPubSub.Key, error.ToString());
    }

    [Fact]
    public void NothingToConnectWithFailsAtRegistration() {
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa().AddWebPubSubMessaging());
        Assert.Throws<ArgumentNullException>(() => ((VifaaBuilder)null!).AddWebPubSubMessaging());
        Assert.Throws<ArgumentNullException>(() => new WebPubSubMessagingClient(null!));
    }

    [Fact]
    public async Task RetrySettingsOutsideWhatTheSdkCanTimeDoNotCrash() {
        var client = Resolve(builder => builder.AddWebPubSubMessaging(options => {
            // Nothing listens on this port, so every attempt fails at once.
            options.ConnectionString = "Endpoint=http://127.0.0.1;Port=1;AccessKey=" + FakeWebPubSub.Key;
            options.HubName = "chat";
        }), retry: new VifaaRetryOptions {
            MaxRetryAttempts = int.MaxValue,
            InitialDelay = TimeSpan.FromDays(100),
            MaxDelay = TimeSpan.MaxValue
        });
        using var source = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.RemoveUserFromAllGroupsAsync("ann", source.Token));
    }

    [Fact]
    public async Task RetriesCanBeTurnedOff() {
        var client = Resolve(builder => builder.AddWebPubSubMessaging(options => {
            options.ConnectionString = "Endpoint=http://127.0.0.1;Port=1;AccessKey=" + FakeWebPubSub.Key;
            options.HubName = "chat";
        }), retry: VifaaRetryOptions.None);

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => client.RemoveUserFromAllGroupsAsync("ann"));
        Assert.Equal(0, error.StatusCode);
    }
}
