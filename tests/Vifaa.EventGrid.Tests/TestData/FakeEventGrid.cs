using System.Net;
using System.Text;
using System.Text.Json;
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Messaging.EventGrid;

namespace Vifaa.EventGrid.Tests.TestData;

/// <summary>The real SDK client over a stand-in for the network. Nothing reaches Azure.</summary>
internal sealed class FakeEventGrid : HttpMessageHandler {
    internal const string Key = "test-access-key==";
    internal const string Endpoint = "https://contoso.westeurope-1.eventgrid.azure.net/api/events";

    internal List<SentRequest> Requests { get; } = new();

    internal Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Respond { get; set; } =
        (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));

    internal EventGridPublishingClient Client(int retries = 0, TokenCredential? credential = null) {
        var options = new EventGridPublisherClientOptions { Transport = new HttpClientTransport(new HttpClient(this)) };
        options.Retry.MaxRetries = retries;
        options.Retry.Delay = TimeSpan.Zero;
        options.Retry.Mode = RetryMode.Fixed;
        return EventGridPublishingClient.FromClient(credential == null
            ? new EventGridPublisherClient(new Uri(Endpoint), new AzureKeyCredential(Key), options)
            : new EventGridPublisherClient(new Uri(Endpoint), credential, options));
    }

    /// <summary>Answers every request with a status, and with the error body that Event Grid documents.</summary>
    internal void Returns(HttpStatusCode status, string? errorCode = null) =>
        Respond = (_, _) => Task.FromResult(Response(status, errorCode));

    internal static HttpResponseMessage Response(HttpStatusCode status, string? errorCode = null) {
        var response = new HttpResponseMessage(status);
        if (errorCode != null)
            response.Content = new StringContent($$$"""{"error":{"code":"{{{errorCode}}}","message":"refused"}}""", Encoding.UTF8, "application/json");
        return response;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        var body = request.Content == null ? [] : await request.Content.ReadAsByteArrayAsync(cancellationToken);
        var headers = request.Headers.ToDictionary(header => header.Key, header => string.Join(",", header.Value), StringComparer.OrdinalIgnoreCase);
        Requests.Add(new SentRequest(request.Method.Method, request.RequestUri!, request.Content?.Headers.ContentType?.MediaType, headers, body));
        return await Respond(request, cancellationToken);
    }
}

internal sealed record SentRequest(string Method, Uri Address, string? ContentType, IReadOnlyDictionary<string, string> Headers, byte[] Body) {
    /// <summary>The events in the request, as the service reads them.</summary>
    internal JsonElement[] Events => JsonDocument.Parse(Body).RootElement.EnumerateArray().ToArray();
}
