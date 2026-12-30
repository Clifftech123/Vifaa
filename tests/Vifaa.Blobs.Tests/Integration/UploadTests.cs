using System.Text;

namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class UploadTests : BlobIntegrationTest {
    [Fact]
    public async Task StreamIsUploadedWithItsContentType() {
        var name = Data.BlobName("json");
        var content = Encoding.UTF8.GetBytes(Data.Text());
        using var stream = new MemoryStream(content);

        await Blobs.UploadBlobAsync(Container, name, stream, "application/json");

        Assert.True(stream.CanRead);
        Assert.Equal("application/json", (await Blobs.GetBlobDetailsAsync(Container, name)).ContentType);
        Assert.Equal(content, await Blobs.DownloadBlobAsBytesAsync(Container, name));
    }

    [Fact]
    public async Task UploadingWithoutOverwriteKeepsTheExistingBlob() {
        var (name, original) = await UploadAsync();

        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => Blobs.UploadBlobAsync(Container, name, Data.Content(), overwrite: false));

        Assert.True(error.StatusCode is 409 or 412);
        Assert.Equal(original, await Blobs.DownloadBlobAsBytesAsync(Container, name));
    }

    [Fact]
    public async Task UploadingReplacesTheBlobByDefault() {
        var (name, _) = await UploadAsync();
        var replacement = Data.Content();

        await Blobs.UploadBlobAsync(Container, name, replacement);

        Assert.Equal(replacement, await Blobs.DownloadBlobAsBytesAsync(Container, name));
    }

    [Fact]
    public async Task FilesAreUploadedUnderTheirBlobNames() {
        var folder = Directory.CreateTempSubdirectory();
        try {
            var path = Path.Combine(folder.FullName, "report.txt");
            var content = Data.Content();
            await File.WriteAllBytesAsync(path, content);
            string single = Data.BlobName(), first = Data.BlobName(), second = Data.BlobName();

            await Blobs.UploadBlobFromFileAsync(Container, single, path);
            var uploaded = await Blobs.UploadBlobsFromFilesAsync(Container,
                new Dictionary<string, string> { [first] = path, [second] = path });

            Assert.Equal([first, second], uploaded);
            Assert.Equal(content, await Blobs.DownloadBlobAsBytesAsync(Container, single));
            Assert.Equal(content, await Blobs.DownloadBlobAsBytesAsync(Container, second));
        }
        finally {
            folder.Delete(true);
        }
    }

    [Fact]
    public async Task AFailedBatchSaysWhatWasAlreadyUploaded() {
        var path = Path.GetTempFileName();
        try {
            var first = Data.BlobName();
            var files = new Dictionary<string, string> { [first] = path, [Data.BlobName()] = path + ".missing" };

            var error = await Assert.ThrowsAsync<AzureStorageException>(
                () => Blobs.UploadBlobsFromFilesAsync(Container, files));

            Assert.Contains(first, error.Message);
            Assert.IsType<FileNotFoundException>(error.InnerException);
        }
        finally {
            File.Delete(path);
        }
    }
}
