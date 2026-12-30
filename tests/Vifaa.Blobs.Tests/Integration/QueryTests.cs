namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class QueryTests : BlobIntegrationTest {
    [Fact]
    public async Task ExistenceAndAddressAreReported() {
        var (name, _) = await UploadAsync();

        Assert.True(await Blobs.BlobExistsAsync(Container, name));
        Assert.False(await Blobs.BlobExistsAsync(Container, Data.BlobName()));
        Assert.EndsWith($"{Container}/{name}", Uri.UnescapeDataString(Blobs.GetBlobUri(Container, name).AbsolutePath));
    }

    [Fact]
    public async Task DetailsDescribeTheBlob() {
        var (name, content) = await UploadAsync();

        var details = await Blobs.GetBlobDetailsAsync(Container, name);

        Assert.Equal(name, details.Name);
        Assert.Equal(Container, details.ContainerName);
        Assert.Equal(content.Length, details.Size);
        Assert.NotNull(details.ETag);
        Assert.NotNull(details.LastModified);
    }

    [Fact]
    public async Task DetailsOfAMissingBlobThrow() {
        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => Blobs.GetBlobDetailsAsync(Container, Data.BlobName()));

        Assert.Equal(404, error.StatusCode);
    }

    [Fact]
    public async Task ListingCanBeLimitedToAPrefix() {
        var (report, _) = await UploadAsync($"reports/{Data.BlobName()}");
        var (invoice, _) = await UploadAsync($"invoices/{Data.BlobName()}");

        var all = await Blobs.GetBlobsAsync(Container).ToListAsync();
        var reports = await Blobs.GetBlobsAsync(Container, "reports/").ToListAsync();

        Assert.Equal([invoice, report], all.Select(blob => blob.Name));
        Assert.Equal([report], reports.Select(blob => blob.Name));
    }

    [Fact]
    public async Task ListingAMissingContainerThrowsWhileReading() {
        var listing = Blobs.GetBlobsAsync($"{Container}-missing");

        var error = await Assert.ThrowsAsync<AzureStorageException>(async () => await listing.ToListAsync());

        Assert.Equal(404, error.StatusCode);
    }
}
