using System.Net;

namespace Vifaa.Tests;

/// <summary>
/// Answers SDK requests without a network, and remembers them. Used for Azure features that no emulator supports,
/// to check the request Azure would receive.
/// </summary>
/// <param name="respond">Builds the answer to a request. By default every request gets an empty 200.</param>
internal sealed class FakeHttpHandler(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) : HttpMessageHandler {
    private readonly List<RecordedRequest> _requests = [];

    public IReadOnlyList<RecordedRequest> Requests {
        get {
            lock (_requests) return [.. _requests];
        }
    }

    public RecordedRequest Last => Requests[^1];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        var body = request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        var headers = request.Headers.Concat(request.Content?.Headers ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>())
            .ToDictionary(h => h.Key, h => string.Join(",", h.Value), StringComparer.OrdinalIgnoreCase);
        lock (_requests) _requests.Add(new RecordedRequest(request.Method, request.RequestUri!, headers, body));
        var response = respond?.Invoke(request) ?? new HttpResponseMessage(HttpStatusCode.OK);
        response.RequestMessage = request;
        return response;
    }

    /// <summary>An answer with a body and headers.</summary>
    public static HttpResponseMessage Answer(HttpStatusCode status, string? body = null, params (string Name, string Value)[] headers) {
        var response = new HttpResponseMessage(status) { Content = new StringContent(body ?? string.Empty) };
        response.Content.Headers.ContentType = null;
        foreach (var (name, value) in headers)
            if (!response.Headers.TryAddWithoutValidation(name, value))
                response.Content.Headers.TryAddWithoutValidation(name, value);
        return response;
    }
}

/// <summary>A request the SDK sent.</summary>
internal sealed record RecordedRequest(HttpMethod Method, Uri Uri, IReadOnlyDictionary<string, string> Headers, string? Body) {
    /// <summary>The value of a query parameter, or null.</summary>
    public string? Query(string name) =>
        Uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Split('=', 2))
            .Where(pair => Uri.UnescapeDataString(pair[0]) == name)
            .Select(pair => pair.Length > 1 ? Uri.UnescapeDataString(pair[1]) : string.Empty)
            .FirstOrDefault();

    /// <summary>The value of a header, or null.</summary>
    public string? Header(string name) => Headers.TryGetValue(name, out var value) ? value : null;
}
