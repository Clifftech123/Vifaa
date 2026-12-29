namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class SafetyTests : BlobIntegrationTest {
    [Fact]
    public async Task ALeadingSlashDoesNotDeleteTheBlobWithoutOne() {
        await Blobs.UploadBlobAsync(Container, "a", Data.Content());

        await Assert.ThrowsAsync<ArgumentException>(() => Blobs.DeleteBlobAsync(Container, "/a"));

        Assert.True(await Blobs.BlobExistsAsync(Container, "a"));
    }

    [Fact]
    public async Task ABadNameStopsABatchBeforeAnythingChanges() {
        await Blobs.UploadBlobAsync(Container, "a", Data.Content());

        await Assert.ThrowsAsync<ArgumentException>(() => Blobs.DeleteBlobsAsync(Container, ["a", "b/../c"]));

        Assert.True(await Blobs.BlobExistsAsync(Container, "a"));
    }

    [Fact]
    public async Task AnUploadReturnsTheETagOfTheStoredBlob() {
        var first = await Blobs.UploadBlobAsync(Container, "a", Data.Content());
        var second = await Blobs.UploadBlobAsync(Container, "a", Data.Content());

        Assert.NotEmpty(first.ETag);
        Assert.NotEqual(first.ETag, second.ETag);
    }
}
