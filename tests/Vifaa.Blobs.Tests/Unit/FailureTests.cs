namespace Vifaa.Blobs.Tests.Unit;

[Trait("Category", "Unit")]
public class FailureTests {
    [Fact]
    public async Task AnUnreachableServiceThrowsTheStorageException() {
        // Nothing listens on port 1, so every attempt fails before reaching a service.
        var blobs = new BlobStorageClient(
            StorageOptions.CreateFromConnectionString(
                "DefaultEndpointsProtocol=http;AccountName=devstoreaccount1;AccountKey=a2V5;BlobEndpoint=http://127.0.0.1:1/devstoreaccount1;"),
            new VifaaRetryOptions { MaxRetryAttempts = 1, InitialDelay = TimeSpan.Zero, MaxDelay = TimeSpan.Zero });

        await Assert.ThrowsAsync<AzureStorageException>(() => blobs.BlobExistsAsync("reports", "a.pdf"));
    }
}
