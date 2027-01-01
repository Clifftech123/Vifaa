using System.Net;
using Azure.Core.Pipeline;
using Azure.Storage;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Vifaa.Queues.Models;
using Vifaa.Tests;

namespace Vifaa.Queues.Tests.Unit;

/// <summary>Metadata, access policies and signatures, against a recorded transport.</summary>
[Trait("Category", "Unit")]
public class SettingsTests {
    private static (QueueStorageClient Queues, FakeHttpHandler Http) Create(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) {
        var http = new FakeHttpHandler(respond ?? (_ => FakeHttpHandler.Answer(HttpStatusCode.NoContent)));
        var options = new QueueClientOptions { Transport = new HttpClientTransport(new HttpClient(http)), Retry = { MaxRetries = 0 } };
        var sdk = new QueueServiceClient(new Uri("https://contoso.queue.core.windows.net"), new StorageSharedKeyCredential("contoso", Convert.ToBase64String(new byte[32])), options);
        return (QueueStorageClient.FromClient(sdk), http);
    }

    [Fact]
    public async Task MetadataIsReadWithKeysThatIgnoreCase() {
        var (queues, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, null, ("x-ms-meta-Owner", "billing"), ("x-ms-approximate-messages-count", "3")));

        var metadata = await queues.GetQueueMetadataAsync("orders");

        Assert.Equal("billing", metadata["owner"]);
        Assert.Equal("metadata", http.Last.Query("comp"));
    }

    [Fact]
    public async Task AQueueHasAtMostFiveAccessPolicies() {
        var (queues, http) = Create();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            queues.SetQueueAccessPolicyAsync("orders", Enumerable.Range(0, 6).Select(i => new QueueSignedIdentifier { Id = $"p{i}" })));

        Assert.Empty(http.Requests);
    }

    [Fact]
    public void AQueueLinkCarriesItsPermissions() {
        var (queues, _) = Create();

        var uri = queues.GenerateQueueSasUri("orders", TimeSpan.FromMinutes(10), QueueAccessPermissions.Add | QueueAccessPermissions.Process);
        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);

        Assert.Equal("/orders", uri.AbsolutePath);
        Assert.Equal(("ap", "https"), (query["sp"], query["spr"]));
        Assert.Throws<ArgumentException>(() => queues.GenerateQueueSasUri("orders", TimeSpan.FromMinutes(10), QueueAccessPermissions.None));
        Assert.Throws<ArgumentOutOfRangeException>(() => queues.GenerateQueueSasUri("orders", TimeSpan.Zero));
    }

    [Fact]
    public async Task AUserDelegationLinkLastsAtMostSevenDays() {
        var (queues, http) = Create();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => queues.GenerateQueueUserDelegationSasUriAsync("orders", TimeSpan.FromDays(8)));

        Assert.Empty(http.Requests);
    }
}
