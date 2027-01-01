using System.Net;
using Azure.Core.Pipeline;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Vifaa.Tests;

namespace Vifaa.Blobs.Tests.Unit;

/// <summary>The request Azure receives for features that Azurite does not support.</summary>
[Trait("Category", "Unit")]
public class RequestTests {
    private const string Account = "https://contoso.blob.core.windows.net";

    private static (BlobStorageClient Blobs, FakeHttpHandler Http) Create(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) {
        var http = new FakeHttpHandler(respond);
        var options = new BlobClientOptions { Transport = new HttpClientTransport(new HttpClient(http)), Retry = { MaxRetries = 0 } };
        var sdk = new BlobServiceClient(new Uri(Account), new StorageSharedKeyCredential("contoso", Convert.ToBase64String(new byte[32])), options);
        return (BlobStorageClient.FromClient(sdk), http);
    }

    [Fact]
    public async Task UndeleteSendsTheUndeleteOperation() {
        var (blobs, http) = Create();

        await blobs.UndeleteBlobAsync("reports", "a.pdf");

        Assert.Equal(HttpMethod.Put, http.Last.Method);
        Assert.Equal("/reports/a.pdf", http.Last.Uri.AbsolutePath);
        Assert.Equal("undelete", http.Last.Query("comp"));
    }

    [Theory]
    [InlineData(true, "true")]
    [InlineData(false, "false")]
    public async Task ALegalHoldIsPlacedOrRemoved(bool hasLegalHold, string header) {
        var (blobs, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, null, ("x-ms-legal-hold", header)));

        await blobs.SetBlobLegalHoldAsync("reports", "a.pdf", hasLegalHold);

        Assert.Equal("legalhold", http.Last.Query("comp"));
        Assert.Equal(header, http.Last.Header("x-ms-legal-hold"));
    }

    [Fact]
    public async Task AnImmutabilityPolicySendsItsDateAndMode() {
        var until = new DateTimeOffset(2030, 1, 2, 3, 4, 5, TimeSpan.Zero);
        var (blobs, http) = Create();

        await blobs.SetBlobImmutabilityPolicyAsync("reports", "a.pdf", until, BlobImmutabilityPolicyMode.Locked);

        Assert.Equal("immutabilityPolicies", http.Last.Query("comp"));
        Assert.Equal("Locked", http.Last.Header("x-ms-immutability-policy-mode"));
        Assert.Equal(until, DateTimeOffset.Parse(http.Last.Header("x-ms-immutability-policy-until-date")!));
    }

    [Fact]
    public async Task AMutablePolicyIsRejected() {
        var (blobs, http) = Create();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            blobs.SetBlobImmutabilityPolicyAsync("reports", "a.pdf", DateTimeOffset.UtcNow.AddDays(1), BlobImmutabilityPolicyMode.Mutable));
        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task DeletingAnImmutabilityPolicySendsADelete() {
        var (blobs, http) = Create();

        await blobs.DeleteBlobImmutabilityPolicyAsync("reports", "a.pdf");

        Assert.Equal(HttpMethod.Delete, http.Last.Method);
        Assert.Equal("immutabilityPolicies", http.Last.Query("comp"));
    }

    [Fact]
    public async Task VersionsOfOnlyThatBlobAreListed() {
        const string listing = """
            <?xml version="1.0" encoding="utf-8"?>
            <EnumerationResults ServiceEndpoint="https://contoso.blob.core.windows.net/" ContainerName="reports"><Blobs>
            <Blob><Name>a.pdf</Name><VersionId>2026-01-01T00:00:00.0000000Z</VersionId><Properties><Content-Length>1</Content-Length><BlobType>BlockBlob</BlobType></Properties></Blob>
            <Blob><Name>a.pdf</Name><VersionId>2026-02-01T00:00:00.0000000Z</VersionId><IsCurrentVersion>true</IsCurrentVersion><Properties><Content-Length>2</Content-Length><BlobType>BlockBlob</BlobType></Properties></Blob>
            <Blob><Name>a.pdf.bak</Name><VersionId>2026-03-01T00:00:00.0000000Z</VersionId><Properties><Content-Length>3</Content-Length><BlobType>BlockBlob</BlobType></Properties></Blob>
            </Blobs><NextMarker /></EnumerationResults>
            """;
        var (blobs, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, listing, ("Content-Type", "application/xml")));

        var versions = await blobs.GetBlobVersionsAsync("reports", "a.pdf").ToListAsync();

        Assert.Equal(["2026-01-01T00:00:00.0000000Z", "2026-02-01T00:00:00.0000000Z"], versions.Select(v => v.VersionId));
        Assert.Equal([null, true], versions.Select(v => v.IsLatestVersion));
        Assert.Contains("versions", http.Last.Query("include")!.Split(','), StringComparer.OrdinalIgnoreCase);
        Assert.Equal("a.pdf", http.Last.Query("prefix"));
    }

    [Fact]
    public async Task AnEarlierVersionIsDeletedByItsId() {
        var (blobs, http) = Create(_ => new HttpResponseMessage(HttpStatusCode.Accepted));

        Assert.True(await blobs.DeleteBlobVersionAsync("reports", "a.pdf", "2026-01-01T00:00:00.0000000Z"));

        Assert.Equal(HttpMethod.Delete, http.Last.Method);
        Assert.Equal("2026-01-01T00:00:00.0000000Z", http.Last.Query("versionid"));
    }

    [Fact]
    public async Task PromotingAVersionCopiesItOverTheBlob() {
        var (blobs, http) = Create(request => request.Method == HttpMethod.Put
            ? FakeHttpHandler.Answer(HttpStatusCode.Accepted, null, ("x-ms-copy-id", "c1"), ("x-ms-copy-status", "success"))
            : FakeHttpHandler.Answer(HttpStatusCode.OK, null, ("x-ms-copy-id", "c1"), ("x-ms-copy-status", "success"), ("x-ms-blob-type", "BlockBlob")));

        await blobs.PromoteBlobVersionAsync("reports", "a.pdf", "2026-01-01T00:00:00.0000000Z");

        var copy = http.Requests.First(r => r.Method == HttpMethod.Put);
        Assert.Equal("/reports/a.pdf", copy.Uri.AbsolutePath);
        Assert.Null(copy.Query("versionid"));
        Assert.Contains("versionid=2026-01-01T00:00:00.0000000Z", Uri.UnescapeDataString(copy.Header("x-ms-copy-source")!), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DeletedContainersAreListedWithTheirVersion() {
        const string listing = """
            <?xml version="1.0" encoding="utf-8"?>
            <EnumerationResults ServiceEndpoint="https://contoso.blob.core.windows.net/"><Containers>
            <Container><Name>old</Name><Deleted>true</Deleted><Version>01D60F8BB59A4652</Version><Properties><Last-Modified>Thu, 01 Jan 2026 00:00:00 GMT</Last-Modified><Etag>"0x1"</Etag><DeletedTime>Fri, 02 Jan 2026 00:00:00 GMT</DeletedTime><RemainingRetentionDays>6</RemainingRetentionDays></Properties></Container>
            <Container><Name>live</Name><Properties><Last-Modified>Thu, 01 Jan 2026 00:00:00 GMT</Last-Modified><Etag>"0x2"</Etag></Properties></Container>
            </Containers><NextMarker /></EnumerationResults>
            """;
        var (blobs, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, listing, ("Content-Type", "application/xml")));

        var deleted = Assert.Single(await blobs.GetDeletedContainersAsync().ToListAsync());

        Assert.Equal(("old", "01D60F8BB59A4652", 6), (deleted.Name, deleted.VersionId, deleted.RemainingRetentionDays));
        Assert.Contains("deleted", http.Last.Query("include")!.Split(","), StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task RestoringAContainerNamesItsVersion() {
        var (blobs, http) = Create(_ => new HttpResponseMessage(HttpStatusCode.Created));

        await blobs.UndeleteContainerAsync("old", "01D60F8BB59A4652");

        Assert.Equal("undelete", http.Last.Query("comp"));
        Assert.Equal("old", http.Last.Header("x-ms-deleted-container-name"));
        Assert.Equal("01D60F8BB59A4652", http.Last.Header("x-ms-deleted-container-version"));
    }

    [Fact]
    public async Task AUserDelegationLinkIsSignedWithTheDelegationKey() {
        const string key = """
            <?xml version="1.0" encoding="utf-8"?>
            <UserDelegationKey><SignedOid>oid</SignedOid><SignedTid>tid</SignedTid><SignedStart>2026-01-01T00:00:00Z</SignedStart><SignedExpiry>2026-01-02T00:00:00Z</SignedExpiry><SignedService>b</SignedService><SignedVersion>2025-01-05</SignedVersion><Value>AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=</Value></UserDelegationKey>
            """;
        var http = new FakeHttpHandler(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, key, ("Content-Type", "application/xml")));
        var options = new BlobClientOptions { Transport = new HttpClientTransport(new HttpClient(http)), Retry = { MaxRetries = 0 } };
        var blobs = BlobStorageClient.FromClient(new BlobServiceClient(new Uri(Account), new FakeCredential("token"), options));

        var link = await blobs.GenerateBlobUserDelegationSasUriAsync("reports", "a.pdf", TimeSpan.FromHours(1));

        Assert.Equal("userdelegationkey", http.Last.Query("comp"));
        Assert.Equal("/reports/a.pdf", link.AbsolutePath);
        Assert.Contains("skoid=oid", link.Query);
        Assert.Contains("sp=r", link.Query);
    }

    [Fact]
    public async Task AUserDelegationLinkLongerThanSevenDaysIsRejected() {
        var (blobs, http) = Create();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            blobs.GenerateContainerUserDelegationSasUriAsync("reports", TimeSpan.FromDays(8)));
        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task AQuerySendsTheSqlExpression() {
        var (blobs, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, string.Empty, ("Content-Type", "avro/binary")));

        try {
            await using var result = await blobs.QueryBlobAsync("reports", "a.csv", "SELECT * FROM BlobStorage");
        }
        catch (Exception) {
            // The empty answer is not a valid result stream; only the request matters here.
        }

        Assert.Equal("query", http.Requests[0].Query("comp"));
        Assert.Contains("SELECT * FROM BlobStorage", http.Requests[0].Body);
    }

    [Theory]
    [InlineData(100)]
    [InlineData(-512)]
    public async Task PageOffsetsOffThe512ByteBoundaryAreRejected(long offset) {
        var (blobs, http) = Create();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => blobs.UploadPagesAsync("disks", "a.vhd", offset, new MemoryStream(new byte[512])));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => blobs.CreatePageBlobAsync("disks", "a.vhd", offset));
        Assert.Empty(http.Requests);
    }

    [Theory]
    [InlineData(14)]
    [InlineData(61)]
    public async Task LeaseDurationsOutside15To60SecondsAreRejected(int seconds) {
        var (blobs, http) = Create();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => blobs.AcquireBlobLeaseAsync("reports", "a.pdf", TimeSpan.FromSeconds(seconds)));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => blobs.AcquireContainerLeaseAsync("reports", TimeSpan.FromSeconds(seconds)));
        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task MoreThanTenTagsAreRejected() {
        var (blobs, http) = Create();
        var tags = Enumerable.Range(0, 11).ToDictionary(i => $"t{i}", i => "v");

        await Assert.ThrowsAsync<ArgumentException>(() => blobs.SetBlobTagsAsync("reports", "a.pdf", tags));
        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task ABlockNameLongerThan64BytesIsRejected() {
        var (blobs, http) = Create();

        await Assert.ThrowsAsync<ArgumentException>(() => blobs.StageBlockAsync("reports", "a.pdf", new string('b', 65), new MemoryStream([1])));
        Assert.Empty(http.Requests);
    }
}
