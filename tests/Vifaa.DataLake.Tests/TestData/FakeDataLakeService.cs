using System.Net;
using Azure.Core.Pipeline;
using Azure.Storage.Files.DataLake;
using Bogus;

namespace Vifaa.DataLake.Tests.TestData;

/// <summary>
/// Stands in for Data Lake Storage, which the Azurite emulator does not support. It records every request the
/// real client sends and answers with a chosen response. It cannot show that Azure accepts a request.
/// </summary>
internal sealed class FakeDataLakeService : HttpMessageHandler {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };

    internal List<FakeRequest> Received { get; } = new();

    /// <summary>The method, path and query of every request.</summary>
    internal IEnumerable<string> Requests => Received.Select(request => $"{request.Method} {request.Uri.PathAndQuery}");

    internal Func<FakeRequest, HttpResponseMessage> Respond { get; set; } = Ok;

    internal DataLakeStorageClient Client(int retries = 0, TimeSpan? timeout = null) =>
        DataLakeStorageClient.FromClient(new DataLakeServiceClient(
            "DefaultEndpointsProtocol=https;AccountName=account;AccountKey=a2V5;", Options(retries, timeout)));

    internal DataLakeClientOptions Options(int retries = 0, TimeSpan? timeout = null) {
        var options = new DataLakeClientOptions { Transport = new HttpClientTransport(new HttpClient(this)) };
        options.Retry.MaxRetries = retries;
        options.Retry.Delay = TimeSpan.Zero;
        if (timeout != null) options.Retry.NetworkTimeout = timeout.Value;
        return options;
    }

    /// <summary>The requests that change something, without the ones that only look.</summary>
    internal IEnumerable<FakeRequest> Changes => Received.Where(request => request.Method is not ("GET" or "HEAD"));

    /// <summary>Answers a request for what is at a path.</summary>
    internal static HttpResponseMessage Found(bool isDirectory) =>
        Response(HttpStatusCode.OK, headers: ("x-ms-meta-hdi_isfolder", isDirectory ? "true" : "false"));

    internal byte[] Content(int length = 64) => _faker.Random.Bytes(length);

    internal static HttpResponseMessage Ok(FakeRequest request) =>
        Response(request.Method == "PUT" ? HttpStatusCode.Created
            : request.Uri.Query.Contains("action=append") ? HttpStatusCode.Accepted : HttpStatusCode.OK);

    internal static HttpResponseMessage Response(HttpStatusCode status, string? errorCode = null, byte[]? body = null, params (string Name, string Value)[] headers) {
        var response = new HttpResponseMessage(status) { Content = new ByteArrayContent(body ?? Array.Empty<byte>()) };
        response.Content.Headers.ContentLength = body?.Length ?? 0;
        response.Headers.TryAddWithoutValidation("ETag", "\"0x1\"");
        response.Content.Headers.TryAddWithoutValidation("Last-Modified", "Tue, 29 Dec 2026 10:00:00 GMT");
        response.Headers.TryAddWithoutValidation("x-ms-creation-time", "Mon, 28 Dec 2026 10:00:00 GMT");
        if (errorCode != null) response.Headers.TryAddWithoutValidation("x-ms-error-code", errorCode);
        foreach (var (name, value) in headers)
            if (!response.Headers.TryAddWithoutValidation(name, value)) response.Content.Headers.TryAddWithoutValidation(name, value);
        return response;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        cancellationToken.ThrowIfCancellationRequested();
        var body = request.Content == null ? Array.Empty<byte>() : await request.Content.ReadAsByteArrayAsync(cancellationToken);
        var headers = request.Headers.Concat(request.Content?.Headers ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>())
            .ToDictionary(header => header.Key, header => string.Join(",", header.Value), StringComparer.OrdinalIgnoreCase);
        var received = new FakeRequest(request.Method.Method, request.RequestUri!, headers, body);
        Received.Add(received);
        var response = Respond(received);
        response.RequestMessage = request;
        return response;
    }
}

/// <summary>What the service received.</summary>
internal sealed record FakeRequest(string Method, Uri Uri, IReadOnlyDictionary<string, string> Headers, byte[] Body) {
    internal string? Header(string name) => Headers.TryGetValue(name, out var value) ? value : null;
}
