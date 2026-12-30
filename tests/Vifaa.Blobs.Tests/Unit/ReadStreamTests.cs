using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Moq;

namespace Vifaa.Blobs.Tests.Unit;

[Trait("Category", "Unit")]
public class ReadStreamTests {
    [Fact]
    public async Task AFailureWhileReadingThrowsTheStorageException() {
        var blob = new Mock<BlobClient>();
        blob.Setup(x => x.DownloadStreamingAsync(It.IsAny<BlobDownloadOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response.FromValue(
                BlobsModelFactory.BlobDownloadStreamingResult(content: new CutOff()), Mock.Of<Response>()));
        var container = new Mock<BlobContainerClient>();
        container.Setup(x => x.GetBlobClient("a.txt")).Returns(blob.Object);
        var service = new Mock<BlobServiceClient>();
        service.Setup(x => x.GetBlobContainerClient("files")).Returns(container.Object);
        await using var content = await BlobStorageClient.FromClient(service.Object).OpenReadBlobAsync("files", "a.txt");

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => content!.CopyToAsync(Stream.Null));

        Assert.IsType<IOException>(error.InnerException);
    }

    private sealed class CutOff : MemoryStream {
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
            throw new IOException("The connection was cut off.");

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            throw new IOException("The connection was cut off.");
    }
}
