namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class TagTests : BlobIntegrationTest {
    [Fact]
    public async Task TagsThatWereSetAreReturned() {
        var (name, _) = await UploadAsync();

        await Blobs.SetBlobTagsAsync(Container, name, new Dictionary<string, string> { ["project"] = "alpha", ["Year"] = "2026" });

        var tags = await Blobs.GetBlobTagsAsync(Container, name);
        Assert.Equal("alpha", tags["project"]);
        Assert.Equal("2026", tags["Year"]);
        Assert.Equal(2, (await Blobs.GetBlobDetailsAsync(Container, name)).TagCount);
    }

    [Fact]
    public async Task AnEmptyDictionaryRemovesTheTags() {
        var (name, _) = await UploadAsync();
        await Blobs.SetBlobTagsAsync(Container, name, new Dictionary<string, string> { ["project"] = "alpha" });

        await Blobs.SetBlobTagsAsync(Container, name, new Dictionary<string, string>());

        Assert.Empty(await Blobs.GetBlobTagsAsync(Container, name));
    }

    [Fact]
    public async Task FindingByTagsReturnsOnlyTheMatchingBlobsOfTheContainer() {
        var (match, _) = await UploadAsync();
        var (other, _) = await UploadAsync();
        var value = Guid.NewGuid().ToString("N");
        await Blobs.SetBlobTagsAsync(Container, match, new Dictionary<string, string> { ["run"] = value });
        await Blobs.SetBlobTagsAsync(Container, other, new Dictionary<string, string> { ["run"] = "other" });

        var found = await Blobs.FindBlobsByTagsAsync($"\"run\" = '{value}'", Container).ToListAsync();

        var blob = Assert.Single(found);
        Assert.Equal(match, blob.Name);
        Assert.Equal(Container, blob.ContainerName);
    }
}
