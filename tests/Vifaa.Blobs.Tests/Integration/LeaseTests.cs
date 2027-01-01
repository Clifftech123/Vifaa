namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class LeaseTests : BlobIntegrationTest {
    [Fact]
    public async Task ALeasedBlobAcceptsWritesOnlyWithTheLease() {
        var (name, _) = await UploadAsync();
        var leaseId = await Blobs.AcquireBlobLeaseAsync(Container, name);

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => Blobs.UploadBlobAsync(Container, name, Data.Content()));
        Assert.Equal(412, error.StatusCode);

        var content = Data.Content();
        await Blobs.UploadBlobAsync(Container, name, content, leaseId: leaseId);
        await Blobs.SetBlobMetadataAsync(Container, name, Data.Metadata(), leaseId);
        Assert.Equal(content, await Blobs.DownloadBlobAsBytesAsync(Container, name));
        Assert.Equal("leased", (await Blobs.GetBlobDetailsAsync(Container, name)).LeaseState);

        await Blobs.ReleaseBlobLeaseAsync(Container, name, leaseId);
        Assert.True(await Blobs.DeleteBlobAsync(Container, name));
    }

    [Fact]
    public async Task ASecondLeaseIsRefusedUntilTheFirstIsBroken() {
        var (name, _) = await UploadAsync();
        await Blobs.AcquireBlobLeaseAsync(Container, name, TimeSpan.FromSeconds(15));

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => Blobs.AcquireBlobLeaseAsync(Container, name));
        Assert.Equal("LeaseAlreadyPresent", error.ErrorCode);

        Assert.Equal(TimeSpan.Zero, await Blobs.BreakBlobLeaseAsync(Container, name, TimeSpan.Zero));
        Assert.False(string.IsNullOrEmpty(await Blobs.AcquireBlobLeaseAsync(Container, name)));
    }

    [Fact]
    public async Task AChangedLeaseIdIsTheOneThatWorks() {
        var (name, _) = await UploadAsync();
        var leaseId = await Blobs.AcquireBlobLeaseAsync(Container, name, TimeSpan.FromSeconds(30));
        var newLeaseId = Guid.NewGuid().ToString();

        await Blobs.ChangeBlobLeaseAsync(Container, name, leaseId, newLeaseId);
        await Blobs.RenewBlobLeaseAsync(Container, name, newLeaseId);

        await Assert.ThrowsAsync<AzureStorageException>(() => Blobs.ReleaseBlobLeaseAsync(Container, name, leaseId));
        await Blobs.ReleaseBlobLeaseAsync(Container, name, newLeaseId);
    }

    [Fact]
    public async Task ALeasedContainerCannotBeDeletedWithoutTheLease() {
        var leaseId = await Blobs.AcquireContainerLeaseAsync(Container);

        await Assert.ThrowsAsync<AzureStorageException>(() => Blobs.DeleteContainerAsync(Container));

        await Blobs.RenewContainerLeaseAsync(Container, leaseId);
        await Blobs.ReleaseContainerLeaseAsync(Container, leaseId);
    }
}
