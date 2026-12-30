using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Vifaa.Identity.Tests.Unit;

/// <summary>
/// Stands in for the identity endpoint that App Service gives an application, on the loopback address. The real
/// managed identity credential talks to it, so nothing reaches Azure.
/// </summary>
internal sealed class FakeIdentityEndpoint : IDisposable {
    private readonly HttpListener _listener = new();
    private readonly string? _previousEndpoint = Environment.GetEnvironmentVariable("IDENTITY_ENDPOINT");
    private readonly string? _previousHeader = Environment.GetEnvironmentVariable("IDENTITY_HEADER");

    public FakeIdentityEndpoint() {
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        _listener.Prefixes.Add($"http://localhost:{port}/");
        _listener.Start();
        Environment.SetEnvironmentVariable("IDENTITY_ENDPOINT", $"http://localhost:{port}/msi/token");
        Environment.SetEnvironmentVariable("IDENTITY_HEADER", "test");
        _ = ServeAsync();
    }

    public List<string> Queries { get; } = [];
    public bool HasIdentity { get; set; } = true;

    private async Task ServeAsync() {
        while (_listener.IsListening) {
            HttpListenerContext context;
            try {
                context = await _listener.GetContextAsync();
            }
            catch (Exception) {
                return; // The listener was closed.
            }

            lock (Queries) Queries.Add(Uri.UnescapeDataString(context.Request.Url!.Query));
            var body = HasIdentity
                ? $$"""{"access_token":"synthetic","expires_on":"{{DateTimeOffset.UtcNow.AddHours(8).ToUnixTimeSeconds()}}","resource":"any","token_type":"Bearer"}"""
                : """{"statusCode":400,"message":"No managed identity found."}""";
            context.Response.StatusCode = HasIdentity ? 200 : 400;
            context.Response.ContentType = "application/json";
            await context.Response.OutputStream.WriteAsync(Encoding.UTF8.GetBytes(body));
            context.Response.Close();
        }
    }

    public void Dispose() {
        Environment.SetEnvironmentVariable("IDENTITY_ENDPOINT", _previousEndpoint);
        Environment.SetEnvironmentVariable("IDENTITY_HEADER", _previousHeader);
        _listener.Close();
    }
}
