using System.Net;
using Bogus;
using Microsoft.Azure.Cosmos;

namespace Vifaa.CosmosDB.Tests.Unit;

/// <summary>The real client against stand-ins for the SDK's container and iterator. Nothing reaches Azure.</summary>
[Trait("Category", "Unit")]
public class ItemTests {
    public sealed record Order(string Id, string Status);

    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly Mock<CosmosClient> _sdk = new();
    private readonly Mock<Container> _container = new();

    public ItemTests() => _sdk.Setup(x => x.GetContainer("shop", "orders")).Returns(_container.Object);

    private CosmosItemClient Client() => CosmosItemClient.FromClient(_sdk.Object, "shop");

    private Order NewOrder() => new(_faker.Random.Guid().ToString("N"), "open");

    private void ReadFails(HttpStatusCode status, int subStatus) =>
        _container.Setup(x => x.ReadItemAsync<Order>("1", new PartitionKey("gh"), null, default))
            .ThrowsAsync(new CosmosException("failed", status, subStatus, "activity", 1));

    [Fact]
    public async Task AnItemIsReadByIdAndPartitionKey() {
        var order = NewOrder();
        var response = new Mock<ItemResponse<Order>>();
        response.Setup(x => x.Resource).Returns(order);
        _container.Setup(x => x.ReadItemAsync<Order>(order.Id, new PartitionKey("gh"), null, default)).ReturnsAsync(response.Object);

        Assert.Equal(order, await Client().GetItemAsync<Order>("orders", order.Id, "gh"));
    }

    [Fact]
    public async Task OnlyAMissingItemIsReturnedAsNull() {
        ReadFails(HttpStatusCode.NotFound, 0);
        Assert.Null(await Client().GetItemIfExistsAsync<Order>("orders", "1", "gh"));

        ReadFails(HttpStatusCode.NotFound, 1003);
        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().GetItemIfExistsAsync<Order>("orders", "1", "gh"));
        Assert.Equal(404, error.StatusCode);
    }

    [Fact]
    public async Task APageCarriesTheTokenForTheNextOne() {
        var orders = new[] { NewOrder(), NewOrder() };
        var page = new Mock<FeedResponse<Order>>();
        page.Setup(x => x.Resource).Returns(orders);
        page.Setup(x => x.ContinuationToken).Returns("next");
        var iterator = new Mock<FeedIterator<Order>>();
        iterator.Setup(x => x.HasMoreResults).Returns(true);
        iterator.Setup(x => x.ReadNextAsync(default)).ReturnsAsync(page.Object);
        QueryDefinition? sent = null;
        QueryRequestOptions? options = null;
        _container.Setup(x => x.GetItemQueryIterator<Order>(It.IsAny<QueryDefinition>(), "start", It.IsAny<QueryRequestOptions>()))
            .Callback<QueryDefinition, string, QueryRequestOptions>((definition, _, request) => (sent, options) = (definition, request))
            .Returns(iterator.Object);
        var query = new CosmosItemQuery("SELECT * FROM c WHERE c.status = @status");
        query.Parameters["@status"] = "open";

        var result = await Client().GetItemsPageAsync<Order>("orders", query, 2, "start", "gh");

        Assert.Equal(orders, result.Items);
        Assert.Equal("next", result.ContinuationToken);
        Assert.Equal(("@status", (object)"open"), Assert.Single(sent!.GetQueryParameters()));
        Assert.Equal((2, new PartitionKey("gh")), (options!.MaxItemCount, options.PartitionKey));
    }

    [Fact]
    public async Task BadArgumentsAreRejected() {
        await Assert.ThrowsAsync<ArgumentException>(() => Client().GetItemAsync<Order>("orders", "a/b", "gh"));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => Client().GetItemsPageAsync<Order>("orders", new CosmosItemQuery("SELECT * FROM c"), 0));
    }

    [Fact]
    public void RegistrationNeedsADatabaseAndAWayToConnect() {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentException>(() => services.AddVifaa().AddCosmosItems(options => options.DatabaseName = "shop"));

        services.AddVifaa().AddCosmosItems(factory: _ => _sdk.Object, databaseName: "shop");
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<ICosmosItemClient>());
    }

    [Fact]
    public async Task AnUnreachableAccountIsAnAzureServiceException() {
        _container.Setup(x => x.ReadItemAsync<Order>("1", new PartitionKey("gh"), null, default))
            .ThrowsAsync(new HttpRequestException("no route"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().GetItemAsync<Order>("orders", "1", "gh"));

        Assert.Equal(0, error.StatusCode);
    }

    [Fact]
    public void ARegisteredSdkClientNeedsOnlyTheDatabaseName() {
        var services = new ServiceCollection();
        services.AddSingleton(_sdk.Object);
        Assert.Throws<ArgumentException>(() => services.AddVifaa().AddCosmosItems());

        services.AddVifaa().AddCosmosItems(options => options.DatabaseName = "shop");
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<ICosmosItemClient>());
    }

    [Fact]
    public async Task AQueryStreamsEveryPage() {
        var orders = new[] { NewOrder(), NewOrder() };
        FeedResponse<Order> Page(Order order) {
            var page = new Mock<FeedResponse<Order>>();
            page.Setup(x => x.GetEnumerator()).Returns(() => new List<Order> { order }.GetEnumerator());
            return page.Object;
        }
        var iterator = new Mock<FeedIterator<Order>>();
        iterator.SetupSequence(x => x.HasMoreResults).Returns(true).Returns(true).Returns(false);
        iterator.SetupSequence(x => x.ReadNextAsync(default)).ReturnsAsync(Page(orders[0])).ReturnsAsync(Page(orders[1]));
        _container.Setup(x => x.GetItemQueryIterator<Order>(It.IsAny<QueryDefinition>(), null, It.IsAny<QueryRequestOptions>()))
            .Returns(iterator.Object);
        var read = new List<Order>();

        await foreach (var order in Client().QueryItemsAsync<Order>("orders", new CosmosItemQuery("SELECT * FROM c")))
            read.Add(order);

        Assert.Equal(orders, read);
    }

    [Fact]
    public async Task CancellingStaysACancellation() {
        _container.Setup(x => x.ReadItemAsync<Order>("1", new PartitionKey("gh"), null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TaskCanceledException());

        await Assert.ThrowsAsync<TaskCanceledException>(
            () => Client().GetItemAsync<Order>("orders", "1", "gh", new CancellationToken(true)));
    }

    [Fact]
    public async Task AQueryCanBeReadTwice() {
        var order = NewOrder();
        var page = new Mock<FeedResponse<Order>>();
        page.Setup(x => x.GetEnumerator()).Returns(() => new List<Order> { order }.GetEnumerator());
        _container.Setup(x => x.GetItemQueryIterator<Order>(It.IsAny<QueryDefinition>(), null, It.IsAny<QueryRequestOptions>()))
            .Returns(() => {
                var iterator = new Mock<FeedIterator<Order>>();
                iterator.SetupSequence(x => x.HasMoreResults).Returns(true).Returns(false);
                iterator.Setup(x => x.ReadNextAsync(default)).ReturnsAsync(page.Object);
                return iterator.Object;
            });
        var orders = Client().QueryItemsAsync<Order>("orders", new CosmosItemQuery("SELECT * FROM c"));

        for (var time = 0; time < 2; time++) {
            var read = new List<Order>();
            await foreach (var item in orders) read.Add(item);
            Assert.Equal([order], read);
        }
    }

    [Fact]
    public async Task AFailedSignInIsAnAzureServiceException() {
        _container.Setup(x => x.ReadItemAsync<Order>("1", new PartitionKey("gh"), null, default))
            .ThrowsAsync(new Azure.Identity.AuthenticationFailedException("no identity"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().GetItemAsync<Order>("orders", "1", "gh"));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
    }
}
