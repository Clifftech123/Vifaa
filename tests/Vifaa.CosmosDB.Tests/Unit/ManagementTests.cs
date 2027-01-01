using System.Net;
using Microsoft.Azure.Cosmos;

namespace Vifaa.CosmosDB.Tests.Unit;

/// <summary>Databases, containers, throughput and users, against stand-ins for the SDK. Nothing reaches Azure.</summary>
[Trait("Category", "Unit")]
public class ManagementTests {
    private readonly Mock<CosmosClient> _sdk = new();
    private readonly Mock<Database> _database = new();
    private readonly Mock<Container> _container = new();

    public ManagementTests() {
        _sdk.Setup(x => x.GetDatabase("shop")).Returns(_database.Object);
        _database.Setup(x => x.GetContainer("orders")).Returns(_container.Object);
    }

    private CosmosManagementClient Client() => CosmosManagementClient.FromClient(_sdk.Object);

    // A permission needs the address of a real container. Creating one reaches nothing.
    private static readonly Container s_realContainer =
        new CosmosClient("AccountEndpoint=https://localhost:8081/;AccountKey=a2V5").GetContainer("shop", "orders");

    [Theory]
    [InlineData(HttpStatusCode.Created, true)]
    [InlineData(HttpStatusCode.OK, false)]
    public async Task CreatingAContainerTellsWhetherItIsNew(HttpStatusCode status, bool created) {
        var response = new Mock<ContainerResponse>();
        response.Setup(x => x.StatusCode).Returns(status);
        var properties = new ContainerProperties("orders", "/customerId");
        _database.Setup(x => x.CreateContainerIfNotExistsAsync(properties, (ThroughputProperties?)null, null, default)).ReturnsAsync(response.Object);

        Assert.Equal(created, await Client().CreateContainerIfNotExistsAsync("shop", properties));
    }

    [Fact]
    public async Task DeletingAMissingContainerReturnsFalse() {
        _container.Setup(x => x.DeleteContainerStreamAsync(null, default)).ReturnsAsync(new ResponseMessage(HttpStatusCode.NotFound));

        Assert.False(await Client().DeleteContainerAsync("shop", "orders"));
    }

    [Fact]
    public async Task AContainerThatExistsIsFound() {
        _container.Setup(x => x.ReadContainerStreamAsync(null, default)).ReturnsAsync(new ResponseMessage(HttpStatusCode.OK));

        Assert.True(await Client().ContainerExistsAsync("shop", "orders"));
    }

    [Fact]
    public async Task ADatabaseWithoutItsOwnThroughputReturnsNull() {
        _database.Setup(x => x.ReadThroughputAsync((RequestOptions?)null, default))
            .ThrowsAsync(new CosmosException("none", HttpStatusCode.NotFound, 0, "a", 1));

        Assert.Null(await Client().GetDatabaseThroughputAsync("shop"));
    }

    [Fact]
    public async Task ContainerThroughputIsReplaced() {
        var throughput = ThroughputProperties.CreateAutoscaleThroughput(4000);

        await Client().SetContainerThroughputAsync("shop", "orders", throughput);

        _container.Verify(x => x.ReplaceThroughputAsync(throughput, null, default), Times.Once);
    }

    [Fact]
    public async Task APermissionTokenLifetimeIsLimited() {
        var permission = new PermissionProperties("read", PermissionMode.Read, s_realContainer);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            Client().UpsertPermissionAsync("shop", "u1", permission, TimeSpan.FromMinutes(5)));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            Client().UpsertPermissionAsync("shop", "u1", permission, TimeSpan.FromHours(25)));
    }

    [Fact]
    public async Task APermissionIsGrantedForTheGivenLifetime() {
        var user = new Mock<User>();
        var response = new Mock<PermissionResponse>();
        var permission = new PermissionProperties("read", PermissionMode.Read, s_realContainer);
        response.Setup(x => x.Resource).Returns(permission);
        _database.Setup(x => x.GetUser("u1")).Returns(user.Object);
        user.Setup(x => x.UpsertPermissionAsync(permission, 7200, null, default)).ReturnsAsync(response.Object);

        Assert.Same(permission, await Client().UpsertPermissionAsync("shop", "u1", permission, TimeSpan.FromHours(2)));
    }

    [Fact]
    public async Task BadNamesAreRejectedBeforeAnyRequest() {
        var client = Client();

        await Assert.ThrowsAsync<ArgumentException>(() => client.DeleteDatabaseAsync("a/b"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.CreateContainerIfNotExistsAsync("shop", null!));
        _sdk.Verify(x => x.GetDatabase(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task RegistrationNeedsAWayToConnect() {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentException>(() => services.AddVifaa().AddCosmosManagement());

        services.AddVifaa().AddCosmosManagement(options => options.AccountEndpoint = new Uri("https://contoso.documents.azure.com:443/"));
        await using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<ICosmosManagementClient>());
    }
}
