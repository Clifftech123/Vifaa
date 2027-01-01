using System.Net;
using Microsoft.Azure.Cosmos;

namespace Vifaa.CosmosDB.Tests.Unit;

/// <summary>Writes, batches and the change feed, against stand-ins for the SDK. Nothing reaches Azure.</summary>
[Trait("Category", "Unit")]
public class WriteTests {
    public sealed record Order(string Id, string CustomerId, int Stock);

    private readonly Mock<CosmosClient> _sdk = new();
    private readonly Mock<Container> _container = new();

    public WriteTests() => _sdk.Setup(x => x.GetContainer("shop", "orders")).Returns(_container.Object);

    private CosmosItemClient Client() => CosmosItemClient.FromClient(_sdk.Object, "shop");

    private static ItemResponse<Order> Response(Order order, string eTag = "\"1\"", double charge = 5.2) {
        var response = new Mock<ItemResponse<Order>>();
        response.Setup(x => x.Resource).Returns(order);
        response.Setup(x => x.ETag).Returns(eTag);
        response.Setup(x => x.RequestCharge).Returns(charge);
        return response.Object;
    }

    [Fact]
    public async Task ACreatedItemComesBackWithItsETagAndCharge() {
        var order = new Order("1", "c1", 3);
        _container.Setup(x => x.CreateItemAsync(order, new PartitionKey("c1"), null, default)).ReturnsAsync(Response(order));

        var result = await Client().CreateItemAsync("orders", order, "c1");

        Assert.Equal((order, "\"1\"", 5.2), (result.Item, result.ETag, result.RequestCharge));
    }

    [Fact]
    public async Task AnETagMakesTheWriteConditional() {
        var order = new Order("1", "c1", 3);
        ItemRequestOptions? sent = null;
        _container.Setup(x => x.ReplaceItemAsync(order, "1", new PartitionKey("c1"), It.IsAny<ItemRequestOptions>(), default))
            .Callback<Order, string, PartitionKey?, ItemRequestOptions, CancellationToken>((_, _, _, options, _) => sent = options)
            .ThrowsAsync(new CosmosException("changed", HttpStatusCode.PreconditionFailed, 0, "a", 1));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().ReplaceItemAsync("orders", "1", order, "c1", "\"0\""));

        Assert.Equal((412, "\"0\""), (error.StatusCode, sent!.IfMatchEtag));
    }

    [Fact]
    public async Task APatchSendsItsOperationsAndCondition() {
        var order = new Order("1", "c1", 2);
        PatchItemRequestOptions? sent = null;
        _container.Setup(x => x.PatchItemAsync<Order>("1", new PartitionKey("c1"), It.IsAny<IReadOnlyList<PatchOperation>>(), It.IsAny<PatchItemRequestOptions>(), default))
            .Callback<string, PartitionKey, IReadOnlyList<PatchOperation>, PatchItemRequestOptions, CancellationToken>((_, _, _, options, _) => sent = options)
            .ReturnsAsync(Response(order));

        var result = await Client().PatchItemAsync<Order>("orders", "1", "c1", [PatchOperation.Increment("/stock", -1)], "FROM c WHERE c.stock > 0");

        Assert.Equal(2, result.Item.Stock);
        Assert.Equal("FROM c WHERE c.stock > 0", sent!.FilterPredicate);
    }

    [Fact]
    public async Task APatchNeedsOneToTenOperations() {
        var client = Client();
        var eleven = Enumerable.Range(0, 11).Select(i => PatchOperation.Set($"/p{i}", i)).ToList();

        await Assert.ThrowsAsync<ArgumentException>(() => client.PatchItemAsync<Order>("orders", "1", "c1", []));
        await Assert.ThrowsAsync<ArgumentException>(() => client.PatchItemAsync<Order>("orders", "1", "c1", eleven));
    }

    [Fact]
    public async Task DeletingAMissingItemReturnsFalse() {
        _container.Setup(x => x.DeleteItemStreamAsync("1", new PartitionKey("c1"), null, default))
            .ReturnsAsync(new ResponseMessage(HttpStatusCode.NotFound));

        Assert.False(await Client().DeleteItemAsync("orders", "1", "c1"));
    }

    [Fact]
    public async Task DeletingAnItemReturnsTrue() {
        _container.Setup(x => x.DeleteItemStreamAsync("1", new PartitionKey("c1"), null, default))
            .ReturnsAsync(new ResponseMessage(HttpStatusCode.NoContent));

        Assert.True(await Client().DeleteItemAsync("orders", "1", "c1"));
    }

    [Fact]
    public async Task ManyItemsAreReadInOneCall() {
        var orders = new[] { new Order("1", "c1", 1), new Order("2", "c2", 2) };
        var page = new Mock<FeedResponse<Order>>();
        page.Setup(x => x.Resource).Returns(orders);
        IReadOnlyList<(string, PartitionKey)>? asked = null;
        _container.Setup(x => x.ReadManyItemsAsync<Order>(It.IsAny<IReadOnlyList<(string, PartitionKey)>>(), null, default))
            .Callback<IReadOnlyList<(string, PartitionKey)>, ReadManyRequestOptions, CancellationToken>((keys, _, _) => asked = keys)
            .ReturnsAsync(page.Object);

        var items = await Client().GetItemsAsync<Order>("orders", [("1", "c1"), ("2", "c2")]);

        Assert.Equal(orders, items);
        Assert.Equal([("1", new PartitionKey("c1")), ("2", new PartitionKey("c2"))], asked);
    }

    [Fact]
    public void AHierarchicalKeyHasOneValuePerLevel() {
        Assert.Throws<ArgumentException>(() => CosmosPartitionKey.Hierarchical());
        Assert.Throws<ArgumentException>(() => CosmosPartitionKey.Hierarchical("a", "b", "c", "d"));
        Assert.Throws<ArgumentException>(() => CosmosPartitionKey.Hierarchical(new object()));
        _ = CosmosPartitionKey.Hierarchical("tenant-7", "user-3", 42);
    }

    [Fact]
    public async Task AHierarchicalKeyReachesTheSdkAsOneKey() {
        var order = new Order("1", "c1", 3);
        var expected = new PartitionKeyBuilder().Add("tenant-7").Add("user-3").Build();
        _container.Setup(x => x.CreateItemAsync(order, expected, null, default)).ReturnsAsync(Response(order));

        var result = await Client().CreateItemAsync("orders", order, CosmosPartitionKey.Hierarchical("tenant-7", "user-3"));

        Assert.Equal(order, result.Item);
    }

    [Fact]
    public async Task AFailedBatchNamesTheOperationThatFailed() {
        var batch = new Mock<TransactionalBatch>();
        var response = new Mock<TransactionalBatchResponse>();
        var results = new[] { BatchResult(HttpStatusCode.FailedDependency), BatchResult(HttpStatusCode.Conflict) };
        response.Setup(x => x.IsSuccessStatusCode).Returns(false);
        response.Setup(x => x.StatusCode).Returns(HttpStatusCode.Conflict);
        response.Setup(x => x.Count).Returns(2);
        response.Setup(x => x[It.IsAny<int>()]).Returns<int>(i => results[i]);
        batch.Setup(x => x.ExecuteAsync(default)).ReturnsAsync(response.Object);
        _container.Setup(x => x.CreateTransactionalBatch(new PartitionKey("c1"))).Returns(batch.Object);

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().ExecuteBatchAsync("orders", "c1", _ => { }));

        Assert.Equal(409, error.StatusCode);
        Assert.Contains("Operation 1 failed", error.Message);
    }

    [Fact]
    public async Task ASuccessfulBatchReturnsEachOperation() {
        var batch = new Mock<TransactionalBatch>();
        var response = new Mock<TransactionalBatchResponse>();
        var results = new[] { BatchResult(HttpStatusCode.Created, "\"a\""), BatchResult(HttpStatusCode.OK, "\"b\"") };
        response.Setup(x => x.IsSuccessStatusCode).Returns(true);
        response.Setup(x => x.Count).Returns(2);
        response.Setup(x => x[It.IsAny<int>()]).Returns<int>(i => results[i]);
        batch.Setup(x => x.ExecuteAsync(default)).ReturnsAsync(response.Object);
        _container.Setup(x => x.CreateTransactionalBatch(new PartitionKey("c1"))).Returns(batch.Object);
        var added = false;

        var outcome = await Client().ExecuteBatchAsync("orders", "c1", _ => added = true);

        Assert.True(added);
        Assert.Equal([(201, "\"a\""), (200, "\"b\"")], outcome.Select(o => (o.StatusCode, o.ETag)));
    }

    [Fact]
    public async Task NoChangesGiveAnEmptyPageWithTheTokenToAskAgain() {
        var page = new Mock<FeedResponse<Order>>();
        page.Setup(x => x.StatusCode).Returns(HttpStatusCode.NotModified);
        page.Setup(x => x.ContinuationToken).Returns("again");
        var iterator = new Mock<FeedIterator<Order>>();
        iterator.Setup(x => x.ReadNextAsync(default)).ReturnsAsync(page.Object);
        _container.Setup(x => x.GetChangeFeedIterator<Order>(It.IsAny<ChangeFeedStartFrom>(), ChangeFeedMode.LatestVersion, It.IsAny<ChangeFeedRequestOptions>()))
            .Returns(iterator.Object);

        var changes = await Client().GetChangesPageAsync<Order>("orders", "before");

        Assert.Empty(changes.Items);
        Assert.Equal("again", changes.ContinuationToken);
    }

    [Fact]
    public async Task ChangedItemsComeWithTheTokenToContinue() {
        var orders = new[] { new Order("1", "c1", 1) };
        var page = new Mock<FeedResponse<Order>>();
        page.Setup(x => x.StatusCode).Returns(HttpStatusCode.OK);
        page.Setup(x => x.Resource).Returns(orders);
        page.Setup(x => x.ContinuationToken).Returns("next");
        var iterator = new Mock<FeedIterator<Order>>();
        iterator.Setup(x => x.ReadNextAsync(default)).ReturnsAsync(page.Object);
        ChangeFeedRequestOptions? options = null;
        _container.Setup(x => x.GetChangeFeedIterator<Order>(It.IsAny<ChangeFeedStartFrom>(), ChangeFeedMode.LatestVersion, It.IsAny<ChangeFeedRequestOptions>()))
            .Callback<ChangeFeedStartFrom, ChangeFeedMode, ChangeFeedRequestOptions>((_, _, o) => options = o)
            .Returns(iterator.Object);

        var changes = await Client().GetChangesPageAsync<Order>("orders", start: CosmosChangeFeedStart.Now, pageSize: 50);

        Assert.Equal(orders, changes.Items);
        Assert.Equal(("next", 50), (changes.ContinuationToken, options!.PageSizeHint));
    }

    private static TransactionalBatchOperationResult BatchResult(HttpStatusCode status, string? eTag = null) {
        var result = new Mock<TransactionalBatchOperationResult>();
        result.Setup(x => x.StatusCode).Returns(status);
        result.Setup(x => x.ETag).Returns(eTag!);
        return result.Object;
    }
}
