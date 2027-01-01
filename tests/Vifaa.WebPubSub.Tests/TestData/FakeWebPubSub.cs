using System.Net;
using System.Text;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Messaging.WebPubSub;

namespace Vifaa.WebPubSub.Tests.TestData;

/// <summary>The real SDK client over a stand-in for the network. Nothing reaches Azure.</summary>
internal sealed class FakeWebPubSub : HttpMessageHandler {
    internal const string Key = "test-access-key-that-is-long-enough-to-sign-with";
    internal const string ConnectionString = "Endpoint=https://contoso.webpubsub.azure.com;AccessKey=" + Key + ";Version=1.0;";

    internal List<SentRequest> Requests { get; } = new();

    internal Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Respond { get; set; } =
        (request, _) => Task.FromResult(new HttpResponseMessage(Success(request)));

    internal WebPubSubMessagingClient Client(int retries = 0, TokenCredential? credential = null) {
        var options = new WebPubSubServiceClientOptions { Transport = new HttpClientTransport(new HttpClient(this)) };
        options.Retry.MaxRetries = retries;
        options.Retry.Delay = TimeSpan.Zero;
        options.Retry.Mode = RetryMode.Fixed;
        return WebPubSubMessagingClient.FromClient(credential == null
            ? new WebPubSubServiceClient(ConnectionString, "chat", options)
            : new WebPubSubServiceClient(new Uri("https://contoso.webpubsub.azure.com"), "chat", credential, options));
    }

    internal void Returns(HttpStatusCode status, string? body = null, string? errorCode = null) =>
        Respond = (_, _) => Task.FromResult(Response(status, body, errorCode));

    internal static HttpResponseMessage Response(HttpStatusCode status, string? body = null, string? errorCode = null) {
        var response = new HttpResponseMessage(status);
        if (body != null) response.Content = new StringContent(body, Encoding.UTF8, "application/json");
        if (errorCode != null) response.Headers.Add("x-ms-error-code", errorCode);
        return response;
    }

    // The status codes the service documents for each operation; the SDK treats any other as a failure.
    private static HttpStatusCode Success(HttpRequestMessage request) {
        var path = request.RequestUri!.AbsolutePath;
        if (path.EndsWith(":send")) return HttpStatusCode.Accepted;
        if (path.EndsWith(":closeConnections")) return HttpStatusCode.NoContent;
        if (request.Method == HttpMethod.Delete) return HttpStatusCode.NoContent;
        return HttpStatusCode.OK;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        var body = request.Content == null ? [] : await request.Content.ReadAsByteArrayAsync(cancellationToken);
        Requests.Add(new SentRequest(request.Method.Method, request.RequestUri!.AbsolutePath, request.RequestUri.Query,
            request.Content?.Headers.ContentType?.MediaType, body));
        return await Respond(request, cancellationToken);
    }
}

internal sealed record SentRequest(string Method, string Path, string Query, string? ContentType, byte[] Body);
