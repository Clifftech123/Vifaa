using System.Net;
using Vifaa.Blobs.Models;

namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class SasLinkTests : BlobIntegrationTest {
    private static readonly HttpClient Http = new();

    [Fact]
    public async Task ABlobLinkReadsThatBlobAndCannotDeleteIt() {
        var (name, content) = await UploadAsync();

        var link = Blobs.GenerateBlobSasUri(Container, name, TimeSpan.FromMinutes(5));

        Assert.Equal(content, await Http.GetByteArrayAsync(link));
        Assert.Equal(HttpStatusCode.Forbidden, (await Http.DeleteAsync(link)).StatusCode);
    }

    [Fact]
    public async Task AContainerLinkWithListPermissionListsTheBlobs() {
        var (name, _) = await UploadAsync("listed.txt");

        var link = Blobs.GenerateContainerSasUri(Container, TimeSpan.FromMinutes(5),
            BlobAccessPermissions.Read | BlobAccessPermissions.List);
        var listing = await Http.GetStringAsync($"{link}&restype=container&comp=list");

        Assert.Contains(name, listing);
    }
}
