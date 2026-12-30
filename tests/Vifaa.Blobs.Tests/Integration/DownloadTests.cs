namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class DownloadTests : BlobIntegrationTest {
    [Fact]
    public async Task ABlobCanBeReadAsAStream() {
        var (name, content) = await UploadAsync();

        await using var stream = await Blobs.OpenReadBlobAsync(Container, name);
        using var copy = new MemoryStream();
        await stream!.CopyToAsync(copy);

        Assert.Equal(content, copy.ToArray());
    }

    [Fact]
    public async Task AMissingBlobReadsAsNull() {
        Assert.Null(await Blobs.OpenReadBlobAsync(Container, Data.BlobName()));
        Assert.Null(await Blobs.DownloadBlobAsBytesAsync(Container, Data.BlobName()));
    }

    [Fact]
    public async Task DownloadingToAFileReplacesItOnlyWhenAsked() {
        var (name, content) = await UploadAsync();
        var folder = Directory.CreateTempSubdirectory();
        try {
            var path = Path.Combine(folder.FullName, "download.txt");
            await File.WriteAllTextAsync(path, "original");

            await Assert.ThrowsAsync<IOException>(
                () => Blobs.DownloadBlobToFileAsync(Container, name, path, overwrite: false));
            Assert.Equal("original", await File.ReadAllTextAsync(path));

            await Blobs.DownloadBlobToFileAsync(Container, name, path);
            Assert.Equal(content, await File.ReadAllBytesAsync(path));
            Assert.Single(folder.GetFiles());
        }
        finally {
            folder.Delete(true);
        }
    }

    [Fact]
    public async Task AFailedDownloadLeavesNoFileBehind() {
        var folder = Directory.CreateTempSubdirectory();
        try {
            await Assert.ThrowsAsync<AzureStorageException>(
                () => Blobs.DownloadBlobToFileAsync(Container, Data.BlobName(), Path.Combine(folder.FullName, "x")));

            Assert.Empty(folder.GetFiles());
        }
        finally {
            folder.Delete(true);
        }
    }
}
