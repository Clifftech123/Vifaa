namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class SnapshotTests : BlobIntegrationTest {
    [Fact]
    public async Task OnlyTheSnapshotsOfThatBlobAreListed() {
        var (name, _) = await UploadAsync("report");
        var (longerName, _) = await UploadAsync("report-final");

        var snapshot = await Blobs.CreateBlobSnapshotAsync(Container, name);
        await Blobs.CreateBlobSnapshotAsync(Container, longerName);

        Assert.Equal([snapshot], await Blobs.GetBlobSnapshotsAsync(Container, name).ToListAsync());
    }

    [Fact]
    public async Task ABlobWithSnapshotsIsNotHalfMoved() {
        var (name, _) = await UploadAsync();
        var destination = Data.BlobName();
        await Blobs.CreateBlobSnapshotAsync(Container, name);

        await Assert.ThrowsAsync<AzureStorageException>(
            () => Blobs.MoveBlobAsync(Container, name, Container, destination));

        Assert.True(await Blobs.BlobExistsAsync(Container, name));
        Assert.False(await Blobs.BlobExistsAsync(Container, destination));
    }

    [Fact]
    public async Task ABlobWithSnapshotsIsDeletedOnlyWhenTheyAreIncluded() {
        var (name, _) = await UploadAsync();
        await Blobs.CreateBlobSnapshotAsync(Container, name);

        await Assert.ThrowsAsync<AzureStorageException>(() => Blobs.DeleteBlobAsync(Container, name));
        Assert.True(await Blobs.DeleteBlobAsync(Container, name, includeSnapshots: true));
    }
}
