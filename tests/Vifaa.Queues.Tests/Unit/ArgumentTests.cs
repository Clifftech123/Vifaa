namespace Vifaa.Queues.Tests.Unit;

/// <summary>Bad arguments are rejected before anything is sent to Azure.</summary>
[Trait("Category", "Unit")]
public class ArgumentTests {
    private static readonly QueueStorageClient Queues = new(StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BlankNamesAndReceiptsAreRejected(string blank) {
        await Assert.ThrowsAsync<ArgumentException>(() => Queues.QueueExistsAsync(blank));
        await Assert.ThrowsAsync<ArgumentException>(() => Queues.SendMessagesAsync(blank, []));
        await Assert.ThrowsAsync<ArgumentException>(() => Queues.DeleteMessageAsync("orders", blank, "receipt"));
        await Assert.ThrowsAsync<ArgumentException>(() => Queues.DeleteMessageAsync("orders", "id", blank));
    }

    [Fact]
    public async Task MissingValuesAreRejected() {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Queues.SendMessageAsync("orders", (string)null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Queues.SendMessageAsync("orders", (byte[])null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Queues.SendMessagesAsync("orders", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => Queues.UpdateMessageAsync("orders", "id", "receipt", null!, TimeSpan.Zero));
        Assert.Throws<ArgumentNullException>(() => QueueStorageClient.FromClient(null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(33)]
    public async Task OnlyOneToThirtyTwoMessagesCanBeAskedFor(int count) {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Queues.ReceiveMessagesAsync("orders", count));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Queues.PeekMessagesAsync("orders", count));
    }
}
