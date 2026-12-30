namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class ContainerTests : BlobIntegrationTest {
    [Fact]
    public async Task CreatingAndDeletingReportWhetherAnythingChanged() {
        var name = $"{Container}-extra";

        Assert.True(await Blobs.CreateContainerIfNotExistsAsync(name));
        Assert.False(await Blobs.CreateContainerIfNotExistsAsync(name));
        Assert.True(await Blobs.ContainerExistsAsync(name));
        Assert.True(await Blobs.DeleteContainerAsync(name));
        Assert.False(await Blobs.DeleteContainerAsync(name));
        Assert.False(await Blobs.ContainerExistsAsync(name));
    }

    [Fact]
    public async Task ContainersAreListedByName() =>
        Assert.Contains(Container, await Blobs.GetContainersAsync().ToListAsync());

    [Fact]
    public async Task MetadataIsReturnedWithTheContainerDetails() {
        var metadata = Data.Metadata();

        await Blobs.SetContainerMetadataAsync(Container, metadata);
        var details = await Blobs.GetContainerDetailsAsync(Container);

        Assert.Equal(Container, details.Name);
        Assert.Equal(metadata["author"], details.Metadata["AUTHOR"]);
    }
}
