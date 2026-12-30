using Vifaa.Blobs.Models;

namespace Vifaa.Blobs.Tests.Unit;

/// <summary>Bad arguments are rejected before anything is sent to Azure.</summary>
[Trait("Category", "Unit")]
public class ArgumentTests {
    private static readonly BlobStorageClient s_blobs = new(StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BlankNamesAreRejected(string blank) {
        await Assert.ThrowsAsync<ArgumentException>(() => s_blobs.ContainerExistsAsync(blank));
        await Assert.ThrowsAsync<ArgumentException>(() => s_blobs.BlobExistsAsync("reports", blank));
        await Assert.ThrowsAsync<ArgumentException>(() => s_blobs.DeleteBlobsAsync(blank, []));
        Assert.Throws<ArgumentException>(() => s_blobs.GetBlobUri(blank, "a"));
        Assert.Throws<ArgumentException>(() => s_blobs.GetBlobSnapshotsAsync("reports", blank));
    }

    [Fact]
    public async Task MissingValuesAreRejected() {
        await Assert.ThrowsAsync<ArgumentNullException>(() => s_blobs.UploadBlobAsync("reports", "a", (Stream)null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => s_blobs.UploadBlobAsync("reports", "a", (byte[])null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => s_blobs.SetBlobMetadataAsync("reports", "a", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => s_blobs.SetContainerMetadataAsync("reports", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => s_blobs.UploadBlobsFromFilesAsync("reports", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => s_blobs.DeleteBlobsAsync("reports", null!));
        Assert.Throws<ArgumentNullException>(() => BlobStorageClient.FromClient(null!));
    }

    [Fact]
    public async Task AnUnknownAccessTierIsRejected() =>
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => s_blobs.SetBlobAccessTierAsync("reports", "a", (BlobAccessTier)99));

    [Theory]
    [InlineData("box/a.txt")]
    [InlineData("box?x=1")]
    [InlineData("Box")]
    public async Task ContainerNamesThatWouldChangeTheRequestAreRejected(string name) =>
        await Assert.ThrowsAsync<ArgumentException>(() => s_blobs.DeleteContainerAsync(name));

    [Theory]
    [InlineData("../other/a.txt")]
    [InlineData("reports/")]
    [InlineData("/reports")]
    [InlineData("folder/../../other/a.txt")]
    [InlineData("..\\other\\a.txt")]
    public async Task BlobNamesThatClimbOutOfTheContainerAreRejected(string name) =>
        await Assert.ThrowsAsync<ArgumentException>(() => s_blobs.DeleteBlobAsync("orders", name));
}
