using System.Net;

namespace Vifaa.NotificationHubs.Tests.Unit;

/// <summary>Stands in for the HTTP transport of the SDK, so the real SDK runs and nothing reaches Azure.</summary>
internal sealed class FakeHub : HttpMessageHandler {
    private readonly Func<int, HttpResponseMessage> _respond;

    public FakeHub(Func<int, HttpResponseMessage>? respond = null) => _respond = respond ?? (_ => Created());

    public List<(Uri Address, Dictionary<string, string> Headers, string Body)> Requests { get; } = [];

    public static HttpResponseMessage Created() {
        var response = new HttpResponseMessage(HttpStatusCode.Created);
        response.Headers.Location = new Uri("https://contoso.servicebus.windows.net/hub/messages/abc-123?api-version=2020-06");
        return response;
    }

    public NotificationHubClient SdkClient(string connectionString, VifaaRetryOptions? retry = null) {
        var settings = new NotificationHubSettings { MessageHandler = this };
        settings.RetryOptions.MaxRetries = retry?.MaxRetryAttempts ?? 0;
        settings.RetryOptions.Delay = TimeSpan.FromMilliseconds(1);
        return new NotificationHubClient(connectionString, "hub", settings);
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        var headers = request.Headers.ToDictionary(header => header.Key, header => string.Join(",", header.Value), StringComparer.OrdinalIgnoreCase);
        Requests.Add((request.RequestUri!, headers, await request.Content!.ReadAsStringAsync(cancellationToken)));
        cancellationToken.ThrowIfCancellationRequested();
        var response = _respond(Requests.Count);
        response.RequestMessage = request;
        return response;
    }
}
