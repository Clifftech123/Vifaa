namespace Vifaa.Queues.Tests.Integration;

[Trait("Category", "Integration")]
public class QueueTests : QueueIntegrationTest {
    [Fact]
    public async Task CreatingAndDeletingReportWhetherAnythingChanged() {
        var name = $"{Queue}-extra";

        Assert.True(await Queues.CreateQueueIfNotExistsAsync(name));
        Assert.False(await Queues.CreateQueueIfNotExistsAsync(name));
        Assert.True(await Queues.QueueExistsAsync(name));
        Assert.True(await Queues.DeleteQueueAsync(name));
        Assert.False(await Queues.DeleteQueueAsync(name));
        Assert.False(await Queues.QueueExistsAsync(name));
    }

    [Fact]
    public async Task QueuesAreListedByName() =>
        Assert.Contains(Queue, await Queues.GetQueuesAsync().ToListAsync());

    [Fact]
    public async Task MessagesAreCountedAndCleared() {
        await Queues.SendMessagesAsync(Queue, Data.Texts(3));
        Assert.Equal(3, await Queues.GetApproximateMessageCountAsync(Queue));

        await Queues.ClearMessagesAsync(Queue);

        Assert.Equal(0, await Queues.GetApproximateMessageCountAsync(Queue));
    }
}
