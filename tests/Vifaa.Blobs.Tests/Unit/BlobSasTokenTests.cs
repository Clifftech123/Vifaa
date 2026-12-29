using Vifaa.Blobs.Models;

namespace Vifaa.Blobs.Tests.Unit;

[Trait("Category", "Unit")]
public class BlobSasTokenTests {
    private static readonly string SyntheticKey = Convert.ToBase64String(new byte[32]);

    [Fact]
    public async Task BlobTokenGrantsOnlyTheRequestedPermissions() {
        using var blobs = new AzureBlobClient(StorageOptions.CreateFromAccountKey("example", SyntheticKey));

        var token = await blobs.GenerateBlobSasTokenAsync("reports", "a.pdf", TimeSpan.FromHours(1),
            BlobSasPermissions.Read | BlobSasPermissions.Write);

        Assert.Contains("sr=b", token);
        Assert.Contains("sp=rw&", token);
    }

    [Fact]
    public async Task ContainerTokenIsReadOnlyByDefault() {
        using var blobs = new AzureBlobClient(StorageOptions.CreateFromAccountKey("example", SyntheticKey));

        var token = await blobs.GenerateContainerSasTokenAsync("reports", TimeSpan.FromHours(1));

        Assert.Contains("sr=c", token);
        Assert.Contains("sp=r&", token);
    }

    [Fact]
    public async Task SigningNeedsAnAccountKey() {
        using var blobs = new AzureBlobClient(StorageOptions.CreateFromSasToken("example", "synthetic"));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => blobs.GenerateBlobSasTokenAsync("reports", "a.pdf", TimeSpan.FromHours(1)));
    }
}
