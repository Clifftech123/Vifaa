using System.Net;
using Azure.Core.Pipeline;
using Azure.Storage.Files.Shares;
using Bogus;

namespace Vifaa.Files.Tests.TestData;

/// <summary>
/// Stands in for Azure Files, which the Azurite emulator does not support. It records every request the real
/// client sends and answers with a chosen response. It cannot show that Azure accepts a request.
/// </summary>
internal sealed class FakeFileService : HttpMessageHandler {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };

    internal List<string> Requests { get; } = new();

    internal Func<HttpRequestMessage, HttpResponseMessage> Respond { get; set; } = Ok;

    internal FileStorageClient Client() {
        var options = new ShareClientOptions { Transport = new HttpClientTransport(new HttpClient(this)) };
        options.Retry.MaxRetries = 0;
        return FileStorageClient.FromClient(new ShareServiceClient(
            "DefaultEndpointsProtocol=https;AccountName=account;AccountKey=a2V5;", options));
    }

    internal byte[] Content(int length = 64) => _faker.Random.Bytes(length);

    internal static HttpResponseMessage Ok(HttpRequestMessage request) =>
        Response(request.Method == HttpMethod.Put ? HttpStatusCode.Created
            : request.Method == HttpMethod.Delete ? HttpStatusCode.Accepted : HttpStatusCode.OK);

    internal static HttpResponseMessage Response(HttpStatusCode status, string? errorCode = null, byte[]? body = null) {
        var response = new HttpResponseMessage(status) { Content = new ByteArrayContent(body ?? Array.Empty<byte>()) };
        response.Headers.TryAddWithoutValidation("ETag", "\"0x1\"");
        response.Content.Headers.TryAddWithoutValidation("Last-Modified", "Tue, 29 Dec 2026 10:00:00 GMT");
        response.Headers.TryAddWithoutValidation("x-ms-request-server-encrypted", "true");
        if (errorCode != null) response.Headers.TryAddWithoutValidation("x-ms-error-code", errorCode);
        return response;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        Requests.Add($"{request.Method} {request.RequestUri!.PathAndQuery}");
        var response = Respond(request);
        // Read the content as a real service would, or a large upload never finishes.
        if (request.Content != null) await request.Content.CopyToAsync(Stream.Null, cancellationToken);
        response.RequestMessage = request;
        return response;
    }
}
