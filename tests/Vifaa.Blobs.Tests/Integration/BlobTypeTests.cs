using System.Text;

namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class BlobTypeTests : BlobIntegrationTest {
    [Fact]
    public async Task StagedBlocksBecomeTheBlobInTheCommittedOrder() {
        var name = Data.BlobName();
        await Blobs.StageBlockAsync(Container, name, "block-2", new MemoryStream("world"u8.ToArray()));
        await Blobs.StageBlockAsync(Container, name, "block-1", new MemoryStream("hello "u8.ToArray()));

        var staged = await Blobs.GetBlockListAsync(Container, name);
        Assert.Empty(staged.CommittedBlocks);
        Assert.Equal(["block-1", "block-2"], staged.UncommittedBlocks.Select(b => b.Id).Order());

        await Blobs.CommitBlockListAsync(Container, name, ["block-1", "block-2"], "text/plain");

        Assert.Equal("hello world", Encoding.UTF8.GetString((await Blobs.DownloadBlobAsBytesAsync(Container, name))!));
        var committed = await Blobs.GetBlockListAsync(Container, name);
        Assert.Equal(["block-1", "block-2"], committed.CommittedBlocks.Select(b => b.Id));
        Assert.Equal(6, committed.CommittedBlocks[0].Size);
        Assert.Equal("text/plain", (await Blobs.GetBlobDetailsAsync(Container, name)).ContentType);
    }

    [Fact]
    public async Task AWriteStreamStoresTheBlobWhenDisposed() {
        var name = Data.BlobName();
        var content = Data.Content(10_000);

        await using (var stream = await Blobs.OpenWriteBlobAsync(Container, name, "application/octet-stream"))
            await stream.WriteAsync(content);

        Assert.Equal(content, await Blobs.DownloadBlobAsBytesAsync(Container, name));
    }

    [Fact]
    public async Task AppendedDataIsAddedToTheEnd() {
        var name = Data.BlobName("log");

        Assert.True(await Blobs.CreateAppendBlobAsync(Container, name, "text/plain"));
        Assert.False(await Blobs.CreateAppendBlobAsync(Container, name));
        var first = await Blobs.AppendBlockAsync(Container, name, new MemoryStream("line 1\n"u8.ToArray()));
        var second = await Blobs.AppendBlockAsync(Container, name, new MemoryStream("line 2\n"u8.ToArray()));

        Assert.Equal(0, first.Offset);
        Assert.Equal(7, second.Offset);
        Assert.Equal(2, second.CommittedBlockCount);
        Assert.Equal("line 1\nline 2\n", Encoding.UTF8.GetString((await Blobs.DownloadBlobAsBytesAsync(Container, name))!));
        Assert.Equal("Append", (await Blobs.GetBlobDetailsAsync(Container, name)).BlobType);
    }

    [Fact]
    public async Task PagesThatWereWrittenAndClearedAreReported() {
        var name = Data.BlobName("vhd");

        Assert.True(await Blobs.CreatePageBlobAsync(Container, name, 4096));
        await Blobs.UploadPagesAsync(Container, name, 0, new MemoryStream(Data.Content(1024)));
        await Blobs.UploadPagesAsync(Container, name, 2048, new MemoryStream(Data.Content(512)));
        await Blobs.ClearPagesAsync(Container, name, 512, 512);

        var ranges = await Blobs.GetPageRangesAsync(Container, name);
        Assert.Equal([(0L, 512L), (2048L, 512L)], ranges.Select(r => (r.Offset, r.Length)));

        await Blobs.ResizePageBlobAsync(Container, name, 8192);
        Assert.Equal(8192, (await Blobs.GetBlobDetailsAsync(Container, name)).Size);
    }

    [Fact]
    public async Task HttpHeadersReplaceTheOnesStored() {
        var (name, _) = await UploadAsync();

        await Blobs.SetBlobHttpHeadersAsync(Container, name, new Azure.Storage.Blobs.Models.BlobHttpHeaders {
            ContentType = "text/csv", CacheControl = "max-age=60", ContentDisposition = "attachment; filename=a.csv"
        });

        var details = await Blobs.GetBlobDetailsAsync(Container, name);
        Assert.Equal("text/csv", details.ContentType);
        Assert.Equal("max-age=60", details.CacheControl);
        Assert.Equal("attachment; filename=a.csv", details.ContentDisposition);
    }
}
