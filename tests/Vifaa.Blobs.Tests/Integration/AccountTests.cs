using System.Net;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;

namespace Vifaa.Blobs.Tests.Integration;

[Trait("Category", "Integration")]
public class AccountTests : BlobIntegrationTest {
    private static readonly HttpClient s_http = new();

    [Fact]
    public async Task StoredAccessPoliciesAndPublicAccessAreSaved() {
        var policy = new BlobSignedIdentifier {
            Id = "read-only",
            AccessPolicy = new BlobAccessPolicy { PolicyExpiresOn = DateTimeOffset.UtcNow.AddDays(1), Permissions = "r" }
        };

        await Blobs.SetContainerAccessPolicyAsync(Container, [policy], PublicAccessType.Blob);

        var saved = await Blobs.GetContainerAccessPolicyAsync(Container);
        Assert.Equal(PublicAccessType.Blob, saved.BlobPublicAccess);
        Assert.Equal("read-only", Assert.Single(saved.SignedIdentifiers).Id);
    }

    [Fact]
    public async Task ServiceSettingsThatWereSetAreReturned() {
        var properties = await Blobs.GetServicePropertiesAsync();
        properties.Cors = [new BlobCorsRule { AllowedOrigins = "https://contoso.com", AllowedMethods = "GET", AllowedHeaders = "*", ExposedHeaders = "*", MaxAgeInSeconds = 60 }];

        await Blobs.SetServicePropertiesAsync(properties);

        try {
            Assert.Equal("https://contoso.com", Assert.Single((await Blobs.GetServicePropertiesAsync()).Cors).AllowedOrigins);
        }
        finally {
            properties.Cors = [];
            await Blobs.SetServicePropertiesAsync(properties);
        }
    }

    [Fact]
    public async Task AccountDetailsAreReturned() {
        var details = await Blobs.GetAccountDetailsAsync();

        Assert.False(string.IsNullOrEmpty(details.SkuName));
        Assert.False(string.IsNullOrEmpty(details.AccountKind));
    }

    [Fact]
    public async Task AnAccountLinkReadsBlobsInAnyContainer() {
        var (name, content) = await UploadAsync();

        var link = Blobs.GenerateAccountSasUri(TimeSpan.FromMinutes(5), AccountSasPermissions.Read, AccountSasResourceTypes.Object);
        var address = new UriBuilder(link) { Path = $"{link.AbsolutePath.TrimEnd('/')}/{Container}/{name}" }.Uri;

        Assert.Equal(content, await s_http.GetByteArrayAsync(address));
        Assert.Equal(HttpStatusCode.Forbidden, (await s_http.DeleteAsync(address)).StatusCode);
    }

    [Fact]
    public async Task ACopyFromAnAddressCopiesTheBlob() {
        var (name, content) = await UploadAsync();
        var source = Blobs.GenerateBlobSasUri(Container, name, TimeSpan.FromMinutes(5));
        var destination = Data.BlobName();

        await Blobs.CopyBlobFromUriAsync(source, Container, destination);

        Assert.Equal(content, await Blobs.DownloadBlobAsBytesAsync(Container, destination));
    }

    [Fact]
    public async Task AStartedCopyIsReportedInTheDetails() {
        var (name, content) = await UploadAsync();
        var source = Blobs.GenerateBlobSasUri(Container, name, TimeSpan.FromMinutes(5));
        var destination = Data.BlobName();

        var copyId = await Blobs.StartCopyBlobFromUriAsync(source, Container, destination);

        var details = await Blobs.GetBlobDetailsAsync(Container, destination);
        Assert.Equal(copyId, details.CopyId);
        Assert.Contains(details.CopyStatus, new[] { "pending", "success" });
    }

    [Fact]
    public async Task SnapshotsAreReadAndDeletedOneByOne() {
        var (name, content) = await UploadAsync();
        var snapshot = await Blobs.CreateBlobSnapshotAsync(Container, name);
        await Blobs.UploadBlobAsync(Container, name, Data.Content());

        await using (var stream = await Blobs.OpenReadBlobSnapshotAsync(Container, name, snapshot)) {
            using var copy = new MemoryStream();
            await stream!.CopyToAsync(copy);
            Assert.Equal(content, copy.ToArray());
        }

        Assert.True(await Blobs.DeleteBlobSnapshotAsync(Container, name, snapshot));
        Assert.False(await Blobs.DeleteBlobSnapshotAsync(Container, name, snapshot));
        Assert.Null(await Blobs.OpenReadBlobSnapshotAsync(Container, name, snapshot));
    }
}
