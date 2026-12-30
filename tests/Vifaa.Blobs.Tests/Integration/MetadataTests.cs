using Vifaa.Blobs.Models;

namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class MetadataTests : BlobIntegrationTest {
    [Fact]
    public async Task MetadataIsReplacedAndItsKeysIgnoreCase() {
        var (name, _) = await UploadAsync();
        await Blobs.SetBlobMetadataAsync(Container, name, new Dictionary<string, string> { ["old"] = "value" });
        var metadata = Data.Metadata();

        await Blobs.SetBlobMetadataAsync(Container, name, metadata);
        var stored = await Blobs.GetBlobMetadataAsync(Container, name);

        Assert.Equal(2, stored.Count);
        Assert.Equal(metadata["author"], stored["Author"]);
    }

    [Fact]
    public async Task ChangingTheContentTypeKeepsTheContentHash() {
        var (name, _) = await UploadAsync();
        var before = await Blobs.GetBlobDetailsAsync(Container, name);

        await Blobs.SetBlobContentTypeAsync(Container, name, "text/markdown");
        var after = await Blobs.GetBlobDetailsAsync(Container, name);

        Assert.Equal("text/markdown", after.ContentType);
        Assert.NotNull(after.ContentHash);
        Assert.Equal(before.ContentHash, after.ContentHash);
    }

    [Theory]
    [InlineData(BlobAccessTier.Cool)]
    [InlineData(BlobAccessTier.Archive)]
    public async Task TheAccessTierIsChanged(BlobAccessTier tier) {
        var (name, _) = await UploadAsync();

        await Blobs.SetBlobAccessTierAsync(Container, name, tier);

        Assert.Equal(tier.ToString(), (await Blobs.GetBlobDetailsAsync(Container, name)).AccessTier);
    }
}
