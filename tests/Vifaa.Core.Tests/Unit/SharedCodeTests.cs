using Vifaa.Blobs;
using Vifaa.Files;
using Vifaa.Queues;
using Vifaa.Tables;

namespace Vifaa.Core.Tests.Unit;

[Trait("Category", "Unit")]
public class SharedCodeTests {
    private static readonly StorageOptions Local = StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true");

    // Azure Files rejects the emulator connection string. No request leaves the machine in these tests.
    private static readonly StorageOptions Remote = StorageOptions.CreateFromSasToken("example", "synthetic");

    [Fact]
    public async Task EveryClientRejectsMissingNamesTheSameWay() {
        Func<string, Task>[] calls = [
            name => new BlobStorageClient(Local).ContainerExistsAsync(name),
            name => new QueueStorageClient(Local).QueueExistsAsync(name),
            name => new TableStorageClient(Local).TableExistsAsync(name),
            name => new FileStorageClient(Remote).ShareExistsAsync(name)
        ];

        foreach (var call in calls) {
            await Assert.ThrowsAsync<ArgumentNullException>(() => call(null!));
            await Assert.ThrowsAsync<ArgumentException>(() => call(" "));
        }
    }

    [Theory]
    [InlineData(typeof(StorageOptions))]
    [InlineData(typeof(BlobStorageClient))]
    [InlineData(typeof(QueueStorageClient))]
    [InlineData(typeof(TableStorageClient))]
    [InlineData(typeof(FileStorageClient))]
    public void SharedCodeStaysInternal(Type type) {
        var names = type.Assembly.GetExportedTypes().Select(t => t.Name);
        Assert.DoesNotContain(names, n => n is "Guard" or "StorageErrors" or "StorageClientFactory");
    }
}
