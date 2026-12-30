using System.Net;
using System.Text;
using Azure.Core.Pipeline;
using Bogus;

namespace Vifaa.CommunicationServices.Tests.Unit;

/// <summary>Stands in for the service below the real Azure SDK clients. Nothing is sent anywhere.</summary>
internal sealed class FakeCommunication : HttpMessageHandler {
    private readonly Queue<Func<HttpResponseMessage>> _answers = new();

    public List<(HttpMethod Method, string Path, string Body, string? OperationId)> Requests { get; } = [];

    public FakeCommunication Answer(HttpStatusCode status, string body) {
        _answers.Enqueue(() => {
            var response = new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            response.Headers.Add("Operation-Location", "https://contoso.communication.azure.com/emails/operations/1");
            return response;
        });
        return this;
    }

    public FakeCommunication Fail(Exception error) {
        _answers.Enqueue(() => throw error);
        return this;
    }

    public HttpClientTransport Transport => new(this);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        var body = request.Content == null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        var operationId = request.Headers.TryGetValues("Operation-Id", out var values) ? values.Single() : null;
        Requests.Add((request.Method, request.RequestUri!.AbsolutePath, body, operationId));
        cancellationToken.ThrowIfCancellationRequested();
        // The last answer repeats, so a retried request gets it again.
        return (_answers.Count > 1 ? _answers.Dequeue() : _answers.Peek())();
    }

    public static readonly string ConnectionString =
        $"endpoint=https://contoso.communication.azure.com/;accesskey={Convert.ToBase64String(new byte[32])}";

    public static VifaaRetryOptions FastRetry => new() { MaxRetryAttempts = 2, InitialDelay = TimeSpan.Zero, MaxDelay = TimeSpan.Zero };

    public static Faker Faker() => new() { Random = new Randomizer(20261229) };

    public CommunicationEmailClient Email(VifaaRetryOptions? retry = null) => new(
        new CommunicationEmailOptions { ConnectionString = ConnectionString }, retry ?? FastRetry, Transport);

    public CommunicationSmsClient Sms(VifaaRetryOptions? retry = null) => new(
        new CommunicationSmsOptions { ConnectionString = ConnectionString }, retry ?? FastRetry, Transport);
}
