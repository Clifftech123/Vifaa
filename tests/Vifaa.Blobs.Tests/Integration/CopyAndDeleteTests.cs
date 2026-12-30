namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class CopyAndDeleteTests : BlobIntegrationTest {
    [Fact]
    public async Task CopyingKeepsTheSource() {
        var (source, content) = await UploadAsync();
        var copy = Data.BlobName();

        await Blobs.CopyBlobAsync(Container, source, Container, copy);

        Assert.Equal(content, await Blobs.DownloadBlobAsBytesAsync(Container, copy));
        Assert.True(await Blobs.BlobExistsAsync(Container, source));
    }

    [Fact]
    public async Task MovingAndRenamingRemoveTheSource() {
        var (source, content) = await UploadAsync();
        string moved = Data.BlobName(), renamed = Data.BlobName();

        await Blobs.MoveBlobAsync(Container, source, Container, moved);
        await Blobs.RenameBlobAsync(Container, moved, renamed);

        Assert.False(await Blobs.BlobExistsAsync(Container, source));
        Assert.False(await Blobs.BlobExistsAsync(Container, moved));
        Assert.Equal(content, await Blobs.DownloadBlobAsBytesAsync(Container, renamed));
    }

    [Fact]
    public async Task RenamingABlobToItsOwnNameIsRejectedAndKeepsIt() {
        var (name, _) = await UploadAsync();

        await Assert.ThrowsAsync<ArgumentException>(() => Blobs.RenameBlobAsync(Container, name, name));

        Assert.True(await Blobs.BlobExistsAsync(Container, name));
    }

    [Fact]
    public async Task DeletingReportsWhatWasThere() {
        var (first, _) = await UploadAsync();
        var (second, _) = await UploadAsync();

        Assert.True(await Blobs.DeleteBlobAsync(Container, first));
        Assert.False(await Blobs.DeleteBlobAsync(Container, first));
        Assert.Equal([second], await Blobs.DeleteBlobsAsync(Container, [second, Data.BlobName()]));
    }
}
