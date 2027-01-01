using Azure;
using Azure.Messaging.EventGrid;

namespace Vifaa.EventGrid.Tests.Unit;

[Trait("Category", "Unit")]
public class RegistrationTests {
    // Nothing listens on this port, so every attempt fails at once.
    private const string Unreachable = "https://127.0.0.1:1/api/events";

    private static IEventGridPublishingClient Resolve(Action<VifaaBuilder> register,
        Action<IServiceCollection>? before = null, VifaaRetryOptions? retry = null) {
        var services = new ServiceCollection();
        before?.Invoke(services);
        register(retry == null ? services.AddVifaa() : services.AddVifaa(options => options.Retry = retry));
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IEventGridPublishingClient>();
        Assert.Same(client, provider.GetRequiredService<IEventGridPublishingClient>());
        return client;
    }

    private static IEventGridPublishingClient ResolveUnreachable(VifaaRetryOptions retry) =>
        Resolve(builder => builder.AddEventGridPublishing(options => {
            options.Endpoint = new Uri(Unreachable);
            options.AccessKey = FakeEventGrid.Key;
        }), retry: retry);

    [Theory]
    [InlineData(null)]
    [InlineData(FakeEventGrid.Key)]
    public void AnEndpointWithOrWithoutAnAccessKeyWorks(string? accessKey) =>
        Assert.NotNull(Resolve(builder => builder.AddEventGridPublishing(options => {
            options.Endpoint = new Uri(FakeEventGrid.Endpoint);
            options.AccessKey = accessKey;
        })));

    [Fact]
    public void AnSdkClientCanBeRegisteredOrMadeByAFactory() {
        var sdk = new EventGridPublisherClient(new Uri(FakeEventGrid.Endpoint), new AzureKeyCredential(FakeEventGrid.Key));

        Assert.NotNull(Resolve(builder => builder.AddEventGridPublishing(), services => services.AddSingleton(sdk)));
        Assert.NotNull(Resolve(builder => builder.AddEventGridPublishing(factory: _ => sdk)));
        Assert.Throws<ArgumentNullException>(() => EventGridPublishingClient.FromClient(null!));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(null, "secretvalue")]
    [InlineData("/api/events", null)]
    [InlineData("http://contoso.westeurope-1.eventgrid.azure.net/api/events", "secretvalue")]
    [InlineData("https://contoso.westeurope-1.eventgrid.azure.net", null)]
    [InlineData("https://user@contoso.westeurope-1.eventgrid.azure.net/api/events", null)]
    [InlineData("https://contoso.westeurope-1.eventgrid.azure.net/api/events?aeg-sas-key=secretvalue", null)]
    [InlineData("https://contoso.westeurope-1.eventgrid.azure.net/api/events#x", null)]
    [InlineData(FakeEventGrid.Endpoint, "")]
    [InlineData(FakeEventGrid.Endpoint, " ")]
    [InlineData(FakeEventGrid.Endpoint, "secretvalue\n")]
    [InlineData(FakeEventGrid.Endpoint, "secretvalué")]
    public void WrongSettingsFailAtRegistration(string? endpoint, string? accessKey) {
        var error = Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa().AddEventGridPublishing(options => {
            options.Endpoint = endpoint == null ? null : new Uri(endpoint, UriKind.RelativeOrAbsolute);
            options.AccessKey = accessKey;
        }));

        Assert.DoesNotContain("secretvalu", error.ToString());
    }

    [Fact]
    public void NothingToConnectWithFailsAtRegistration() {
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa().AddEventGridPublishing());
        Assert.Throws<ArgumentNullException>(() => ((VifaaBuilder)null!).AddEventGridPublishing());
        Assert.Throws<ArgumentNullException>(() => new EventGridPublishingClient(null!));
    }

    [Fact]
    public async Task RetrySettingsOutsideWhatTheSdkCanTimeDoNotCrash() {
        var client = ResolveUnreachable(new VifaaRetryOptions {
            MaxRetryAttempts = int.MaxValue,
            InitialDelay = TimeSpan.FromDays(100),
            MaxDelay = TimeSpan.MaxValue
        });
        using var source = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.SendEventAsync(EventGridOutgoingEvent.FromText("/s", "t", "x"), source.Token));
    }

    [Fact]
    public async Task RetriesCanBeTurnedOff() {
        var error = await Assert.ThrowsAsync<AzureServiceException>(() => ResolveUnreachable(VifaaRetryOptions.None)
            .SendEventAsync(EventGridOutgoingEvent.FromText("/s", "t", "x")));

        Assert.Equal(0, error.StatusCode);
    }

    [Fact]
    public void ANamespaceClientComesFromSettingsOrAFactory() {
        static IEventGridNamespaceClient ResolveNamespace(Action<VifaaBuilder> register) {
            var services = new ServiceCollection();
            register(services.AddVifaa());
            using var provider = services.BuildServiceProvider();
            return provider.GetRequiredService<IEventGridNamespaceClient>();
        }
        var key = new AzureKeyCredential("key");
        var endpoint = new Uri("https://contoso.westus-1.eventgrid.azure.net");
        var made = EventGridNamespaceClient.FromClients(new Azure.Messaging.EventGrid.Namespaces.EventGridSenderClient(endpoint, "orders", key),
            subscription => new Azure.Messaging.EventGrid.Namespaces.EventGridReceiverClient(endpoint, "orders", subscription, key));

        Assert.Same(made, ResolveNamespace(builder => builder.AddEventGridNamespace(factory: _ => made)));
        Assert.NotNull(ResolveNamespace(builder => builder.AddEventGridNamespace(options => {
            options.Endpoint = endpoint;
            options.TopicName = "orders";
            options.AccessKey = "key";
        })));
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa().AddEventGridNamespace());
    }
}
