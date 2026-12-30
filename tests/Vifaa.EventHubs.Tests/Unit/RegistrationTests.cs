using Azure.Messaging.EventHubs.Producer;
using Azure.Storage.Blobs;

namespace Vifaa.EventHubs.Tests.Unit;

/// <summary>Registration and the checks on the settings.</summary>
[Trait("Category", "Unit")]
public class RegistrationTests {
    private const string Namespace = "contoso.servicebus.windows.net";
    private const string HubConnection = "Endpoint=sb://contoso.servicebus.windows.net/;SharedAccessKeyName=app;SharedAccessKey=c2VjcmV0";
    private const string StorageConnection = "DefaultEndpointsProtocol=https;AccountName=contoso;AccountKey=c2VjcmV0;EndpointSuffix=core.windows.net";
    private static readonly Uri s_container = new("https://contoso.blob.core.windows.net/order-checkpoints");

    private static EventHubsProcessingOptions Processing(Action<EventHubsProcessingOptions>? change = null) {
        var options = new EventHubsProcessingOptions {
            FullyQualifiedNamespace = Namespace,
            EventHubName = "orders",
            CheckpointContainerUri = s_container
        };
        change?.Invoke(options);
        return options;
    }

    [Fact]
    public async Task BothClientsCanBeRegistered() {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentException>(() => services.AddVifaa().AddEventHubsSending());
        Assert.Throws<ArgumentException>(() => services.AddVifaa().AddEventHubsProcessing());

        services.AddVifaa()
            .AddEventHubsSending(options => options.ConnectionString = HubConnection + ";EntityPath=orders")
            .AddEventHubsProcessing(options => {
                options.ConnectionString = HubConnection;
                options.EventHubName = "orders";
                options.CheckpointConnectionString = StorageConnection;
                options.CheckpointContainerName = "order-checkpoints";
            });
        await using var provider = services.BuildServiceProvider();

        Assert.Same(provider.GetRequiredService<IEventHubsSendingClient>(), provider.GetRequiredService<IEventHubsSendingClient>());
        Assert.NotNull(provider.GetRequiredService<IEventHubsProcessingClient>());
    }

    [Fact]
    public async Task YourOwnSdkClientsAreUsed() {
        var producer = new Mock<EventHubProducerClient>();
        producer.Setup(x => x.CreateBatchAsync(It.IsAny<CreateBatchOptions>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException());
        var services = new ServiceCollection();
        services.AddVifaa()
            .AddEventHubsSending(factory: _ => producer.Object)
            .AddEventHubsProcessing(factory: _ => new StandInProcessorClient(Mock.Of<BlobContainerClient>()));
        await using var provider = services.BuildServiceProvider();

        await Assert.ThrowsAsync<AzureServiceException>(
            () => provider.GetRequiredService<IEventHubsSendingClient>().SendEventAsync(new EventHubsOutgoingEvent("x")));
        Assert.NotNull(provider.GetRequiredService<IEventHubsProcessingClient>());
    }

    [Theory]
    [InlineData(null, null, "orders")]
    [InlineData(HubConnection, Namespace, "orders")]
    [InlineData(null, Namespace, null)]
    [InlineData(null, "https://contoso.servicebus.windows.net", "orders")]
    [InlineData(HubConnection, null, null)]
    [InlineData(HubConnection + ";EntityPath=payments", null, "orders")]
    [InlineData("Endpoint=sb://contoso.servicebus.windows.net/", null, "orders")]
    [InlineData("nonsense", null, "orders")]
    public void EventHubSettingsAreChecked(string? connectionString, string? fullyQualifiedNamespace, string? eventHubName) {
        var options = new EventHubsSendingOptions {
            ConnectionString = connectionString,
            FullyQualifiedNamespace = fullyQualifiedNamespace,
            EventHubName = eventHubName
        };

        Assert.Throws<ArgumentException>(options.Validate);
    }

    [Fact]
    public void CheckpointSettingsAreChecked() {
        Processing().Validate();

        Assert.Throws<ArgumentException>(Processing(options => options.CheckpointContainerUri = null).Validate);
        Assert.Throws<ArgumentException>(Processing(options => options.CheckpointConnectionString = StorageConnection).Validate);
        Assert.Throws<ArgumentException>(Processing(options => options.CheckpointContainerName = "checkpoints").Validate);
        Assert.Throws<ArgumentException>(Processing(options => options.ConsumerGroup = " ").Validate);
        foreach (var address in new[] {
            "http://contoso.blob.core.windows.net/checkpoints", "https://contoso.blob.core.windows.net",
            "https://contoso.blob.core.windows.net/checkpoints/blob", "https://contoso.blob.core.windows.net/checkpoints?sig=secret"
        })
            Assert.Throws<ArgumentException>(Processing(options => options.CheckpointContainerUri = new Uri(address)).Validate);
    }

    [Fact]
    public void ABadStorageConnectionStringIsNotRepeatedInTheError() {
        var error = Assert.Throws<ArgumentException>(Processing(options => {
            options.CheckpointContainerUri = null;
            options.CheckpointConnectionString = "AccountKey=secret";
            options.CheckpointContainerName = "checkpoints";
        }).Validate);

        Assert.DoesNotContain("secret", error.ToString());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task UnusualRetrySettingsAreAccepted(int attempts) {
        var retry = new VifaaRetryOptions { MaxRetryAttempts = attempts, InitialDelay = TimeSpan.Zero };

        _ = new EventHubsProcessingClient(Processing(), retry);
        await using var client = new EventHubsSendingClient(
            new EventHubsSendingOptions { FullyQualifiedNamespace = Namespace, EventHubName = "orders" }, retry);
    }

    [Fact]
    public async Task ACancelledRunOfARealProcessorEndsCleanly() {
        await new EventHubsProcessingClient(Processing(), VifaaRetryOptions.None)
            .ProcessEventsAsync((_, _) => Task.CompletedTask, _ => Task.CompletedTask, new CancellationToken(true));
    }
}
