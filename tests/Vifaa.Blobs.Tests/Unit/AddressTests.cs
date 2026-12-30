namespace Vifaa.Blobs.Tests.Unit;

[Trait("Category", "Unit")]
public class AddressTests {
    [Fact]
    public void ABlobAddressDoesNotCarryTheSasToken() {
        var blobs = new BlobStorageClient(StorageOptions.CreateFromConnectionString(
            "BlobEndpoint=https://account.blob.core.windows.net/;SharedAccessSignature=sv=2022-11-02&ss=b&sp=rwdl&sig=secret"));

        Assert.Equal("https://account.blob.core.windows.net/data/file.txt", blobs.GetBlobUri("data", "file.txt").ToString());
    }

    [Theory]
    [InlineData("$root")]
    [InlineData("$web")]
    [InlineData("$logs")]
    [InlineData("$blobchangefeed")]
    public void AzuresOwnContainersAreAccepted(string container) {
        var blobs = new BlobStorageClient(StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true"));

        Assert.EndsWith("/file.txt", blobs.GetBlobUri(container, "file.txt").AbsolutePath);
    }
}
