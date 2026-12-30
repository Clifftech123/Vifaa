using System.Net;
using Vifaa.Files.Tests.TestData;

namespace Vifaa.Files.Tests.Unit;

/// <summary>What the client sends to Azure, and what it makes of the answer.</summary>
[Trait("Category", "Unit")]
public class RequestTests {
    private readonly FakeFileService _azure = new();

    [Fact]
    public async Task UploadCreatesTheDirectoriesThenTheFileThenWritesIt() {
        var result = await _azure.Client().UploadFileAsync("documents", "a/b/file.bin", _azure.Content());

        Assert.Equal(
            ["PUT /documents/a?restype=directory", "PUT /documents/a/b?restype=directory",
             "PUT /documents/a/b/file.bin", "PUT /documents/a/b/file.bin?comp=range"],
            _azure.Requests);
        Assert.NotEmpty(result.ETag);
    }

    [Fact]
    public async Task DeleteAimsAtExactlyTheNamedFile() {
        Assert.True(await _azure.Client().DeleteFileAsync("documents", "a/file.txt"));

        Assert.Equal(["DELETE /documents/a/file.txt"], _azure.Requests);
    }

    [Theory]
    [InlineData("ResourceNotFound")]
    [InlineData("ParentNotFound")]
    public async Task AMissingFileIsFalseOrNull(string code) {
        _azure.Respond = _ => FakeFileService.Response(HttpStatusCode.NotFound, code);
        var files = _azure.Client();

        Assert.False(await files.DeleteFileAsync("documents", "a/file.txt"));
        Assert.Null(await files.OpenReadFileAsync("documents", "a/file.txt"));
        Assert.Null(await files.DownloadFileAsBytesAsync("documents", "a/file.txt"));
    }

    [Fact]
    public async Task AFailureCarriesTheStatusAndTheErrorCode() {
        _azure.Respond = _ => FakeFileService.Response(HttpStatusCode.NotFound, "ShareNotFound");

        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => _azure.Client().GetFileDetailsAsync("documents", "file.txt"));

        Assert.Equal((404, "ShareNotFound"), (error.StatusCode, error.ErrorCode));
    }

    [Fact]
    public async Task AnExistingFileIsNotReplacedWhenOverwriteIsFalse() {
        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => _azure.Client().UploadFileAsync("documents", "file.bin", _azure.Content(), overwrite: false));

        Assert.Equal(409, error.StatusCode);
        Assert.DoesNotContain(_azure.Requests, request => request.StartsWith("PUT"));
    }

    [Fact]
    public async Task ACopyThatFailsInAzureThrows() {
        _azure.Respond = request => {
            var response = FakeFileService.Response(HttpStatusCode.Accepted);
            response.Headers.TryAddWithoutValidation("x-ms-copy-id", "1");
            response.Headers.TryAddWithoutValidation("x-ms-copy-status", "failed");
            return response;
        };

        await Assert.ThrowsAsync<AzureStorageException>(
            () => _azure.Client().CopyFileAsync("documents", "a.txt", "documents", "b.txt"));
    }

    [Theory]
    [InlineData("ShareAlreadyExists")]
    [InlineData("ResourceAlreadyExists")]
    public async Task CreatingSomethingThatExistsReturnsFalse(string code) {
        _azure.Respond = _ => FakeFileService.Response(HttpStatusCode.Conflict, code);
        var files = _azure.Client();

        if (code.StartsWith("Share")) Assert.False(await files.CreateShareIfNotExistsAsync("documents"));
        else Assert.False(await files.CreateDirectoryIfNotExistsAsync("documents", "reports"));
    }

    [Fact]
    public async Task ALargeStreamIsUploadedInPartsFromItsCurrentPosition() {
        var content = new MemoryStream(_azure.Content(10 * 1024 * 1024)) { Position = 1024 };

        await _azure.Client().UploadFileAsync("documents", "large.bin", content);

        Assert.Equal(3, _azure.Requests.Count(request => request.EndsWith("comp=range")));
    }
}
