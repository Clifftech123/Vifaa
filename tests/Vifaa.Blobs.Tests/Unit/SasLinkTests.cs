using Vifaa.Blobs.Models;

namespace Vifaa.Blobs.Tests.Unit;

[Trait("Category", "Unit")]
public class SasLinkTests {
    // A made-up account and key: links are signed on this machine, so nothing is sent anywhere.
    private static readonly BlobStorageClient s_blobs =
        new(StorageOptions.CreateFromAccountKey("example", Convert.ToBase64String(new byte[32])));

    [Fact]
    public void ABlobLinkGrantsOnlyTheRequestedPermissionsOverHttps() {
        var link = s_blobs.GenerateBlobSasUri("reports", "a.pdf", TimeSpan.FromHours(1),
            BlobAccessPermissions.Read | BlobAccessPermissions.Write);

        Assert.Contains("sr=b", link.Query);
        Assert.Contains("spr=https&", link.Query);
        Assert.Contains("sp=rw&", link.Query);
    }

    [Fact]
    public void AContainerLinkIsReadOnlyByDefault() {
        var link = s_blobs.GenerateContainerSasUri("reports", TimeSpan.FromHours(1));

        Assert.Contains("sr=c", link.Query);
        Assert.Contains("sp=r&", link.Query);
    }

    [Fact]
    public void ALinkNeedsAFutureExpiryAndAPermission() {
        Assert.Throws<ArgumentOutOfRangeException>(() => s_blobs.GenerateBlobSasUri("reports", "a", TimeSpan.Zero));
        Assert.Throws<ArgumentException>(
            () => s_blobs.GenerateContainerSasUri("reports", TimeSpan.FromHours(1), BlobAccessPermissions.None));
    }

    [Fact]
    public void ALinkNeedsTheAccountKey() {
        var blobs = new BlobStorageClient(StorageOptions.CreateFromSasToken("example", "sv=2025-01-05&sig=made-up"));

        Assert.Throws<InvalidOperationException>(() => blobs.GenerateBlobSasUri("reports", "a", TimeSpan.FromHours(1)));
    }
}
