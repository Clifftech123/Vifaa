namespace Vifaa.Queues.Tests.Unit;

/// <summary>Bad arguments are rejected before anything is sent to Azure.</summary>
[Trait("Category", "Unit")]
public class ArgumentTests {
    private static readonly QueueStorageClient s_queues = new(StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BlankNamesAndReceiptsAreRejected(string blank) {
        await Assert.ThrowsAsync<ArgumentException>(() => s_queues.QueueExistsAsync(blank));
        await Assert.ThrowsAsync<ArgumentException>(() => s_queues.SendMessagesAsync(blank, []));
        await Assert.ThrowsAsync<ArgumentException>(() => s_queues.DeleteMessageAsync("orders", blank, "receipt"));
        await Assert.ThrowsAsync<ArgumentException>(() => s_queues.DeleteMessageAsync("orders", "id", blank));
    }

    [Fact]
    public async Task MissingValuesAreRejected() {
        await Assert.ThrowsAsync<ArgumentNullException>(() => s_queues.SendMessageAsync("orders", (string)null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => s_queues.SendMessageAsync("orders", (byte[])null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => s_queues.SendMessagesAsync("orders", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => s_queues.UpdateMessageAsync("orders", "id", "receipt", null!, TimeSpan.Zero));
        Assert.Throws<ArgumentNullException>(() => QueueStorageClient.FromClient(null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(33)]
    public async Task OnlyOneToThirtyTwoMessagesCanBeAskedFor(int count) {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => s_queues.ReceiveMessagesAsync("orders", count));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => s_queues.PeekMessagesAsync("orders", count));
    }

    [Theory]
    [InlineData("orders/messages")]
    [InlineData("orders?x=1")]
    [InlineData("..")]
    [InlineData("Orders")]
    public async Task NamesThatWouldChangeTheRequestAreRejected(string name) {
        await Assert.ThrowsAsync<ArgumentException>(() => s_queues.DeleteQueueAsync(name));
        await Assert.ThrowsAsync<ArgumentException>(() => s_queues.SendMessagesAsync(name, []));
    }

    [Fact]
    public async Task BadIdentifiersAndBatchesAreRejected() {
        await Assert.ThrowsAsync<ArgumentException>(() => s_queues.DeleteMessageAsync("orders", "../other", "receipt"));
        await Assert.ThrowsAsync<ArgumentException>(() => s_queues.SendMessagesAsync("orders", ["first", null!]));
    }
}
