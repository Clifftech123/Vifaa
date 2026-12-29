using Vifaa.Blobs.Models;

namespace Vifaa.Blobs.Tests.Unit;

/// <summary>Bad arguments are rejected before anything is sent to Azure.</summary>
[Trait("Category", "Unit")]
public class ArgumentTests {
    private static readonly BlobStorageClient Blobs = new(StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BlankNamesAreRejected(string blank) {
        await Assert.ThrowsAsync<ArgumentException>(() => Blobs.ContainerExistsAsync(blank));
        await Assert.ThrowsAsync<ArgumentException>(() => Blobs.BlobExistsAsync("reports", blank));
        await Assert.ThrowsAsync<ArgumentException>(() => Blobs.DeleteBlobsAsync(blank, []));
        Assert.Throws<ArgumentException>(() => Blobs.GetBlobUri(blank, "a"));
        Assert.Throws<ArgumentException>(() => Blobs.GetBlobSnapshotsAsync("reports", blank));
    }

    [Fact]
    public async Task MissingValuesAreRejected() {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Blobs.UploadBlobAsync("reports", "a", (Stream)null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Blobs.UploadBlobAsync("reports", "a", (byte[])null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Blobs.SetBlobMetadataAsync("reports", "a", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Blobs.SetContainerMetadataAsync("reports", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Blobs.UploadBlobsFromFilesAsync("reports", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Blobs.DeleteBlobsAsync("reports", null!));
        Assert.Throws<ArgumentNullException>(() => BlobStorageClient.FromClient(null!));
    }

    [Fact]
    public async Task AnUnknownAccessTierIsRejected() =>
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => Blobs.SetBlobAccessTierAsync("reports", "a", (BlobAccessTier)99));
}
