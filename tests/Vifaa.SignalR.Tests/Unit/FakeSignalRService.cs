using System.Net;
using System.Net.Sockets;

namespace Vifaa.SignalR.Tests.Unit;

/// <summary>Answers the SDK's REST requests on the loopback address. Nothing reaches Azure.</summary>
internal sealed class FakeSignalRService : IDisposable {
    private readonly HttpListener _listener = new();
    private readonly int _port;

    public FakeSignalRService() {
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        _port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        _listener.Prefixes.Add($"http://localhost:{_port}/");
        _listener.Start();
        _ = ServeAsync();
    }

    public string AccessKey { get; } = new string('k', 44);
    public string ConnectionString => $"Endpoint=http://localhost;Port={_port};AccessKey={AccessKey};Version=1.0;";
    public List<(string Method, string Path, string Query, string Body)> Requests { get; } = [];
    public Func<HttpListenerRequest, (int Status, string? ErrorCode)> Answer { get; set; } = _ => (202, null);
    public Func<HttpListenerRequest, string?> Body { get; set; } = _ => null;

    private async Task ServeAsync() {
        while (_listener.IsListening) {
            HttpListenerContext context;
            try {
                context = await _listener.GetContextAsync();
            }
            catch (Exception) {
                return; // The listener was closed.
            }

            using var reader = new StreamReader(context.Request.InputStream);
            var body = await reader.ReadToEndAsync();
            var url = context.Request.RawUrl!.Split('?');
            lock (Requests) Requests.Add((context.Request.HttpMethod, url[0], url.Length > 1 ? url[1] : "", body));
            var (status, errorCode) = Answer(context.Request);
            context.Response.StatusCode = status;
            if (errorCode != null) context.Response.Headers["x-ms-error-code"] = errorCode;
            if (Body(context.Request) is { } json) {
                context.Response.ContentType = "application/json";
                var bytes = System.Text.Encoding.UTF8.GetBytes(json);
                await context.Response.OutputStream.WriteAsync(bytes);
            }
            context.Response.Close();
        }
    }

    public void Dispose() => _listener.Close();
}
