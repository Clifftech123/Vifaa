using System.Net;
using Azure.Core.Pipeline;
using Azure.Security.KeyVault.Certificates;
using Azure.Security.KeyVault.Keys;
using Azure.Security.KeyVault.Secrets;
using Vifaa.Tests;

namespace Vifaa.KeyVault.Tests.TestData;

/// <summary>
/// A vault on a recorded transport. Key Vault clients first send a request without a token and expect a challenge,
/// so a request without one is answered 401 with the challenge, as the service does.
/// </summary>
internal sealed class FakeVault {
    internal static readonly Uri VaultUri = new("https://contoso.vault.azure.net/");

    internal FakeVault(Func<HttpRequestMessage, HttpResponseMessage> respond) =>
        Http = new FakeHttpHandler(request => request.Headers.Authorization == null
            ? FakeHttpHandler.Answer(HttpStatusCode.Unauthorized, null,
                ("WWW-Authenticate", "Bearer authorization=\"https://login.microsoftonline.com/tenant\", resource=\"https://vault.azure.net\""))
            : respond(request));

    internal FakeHttpHandler Http { get; }

    /// <summary>The requests that carried a token: the ones the operation meant to send.</summary>
    internal List<RecordedRequest> Sent => Http.Requests.Where(request => request.Header("Authorization") != null).ToList();

    private T Options<T>(T options) where T : Azure.Core.ClientOptions {
        options.Transport = new HttpClientTransport(new HttpClient(Http));
        options.Retry.MaxRetries = 0;
        return options;
    }

    internal KeyVaultSecretClient Secrets() =>
        KeyVaultSecretClient.FromClient(new SecretClient(VaultUri, new FakeCredential("test-token"), Options(new SecretClientOptions())));

    internal KeyVaultKeyClient Keys() =>
        KeyVaultKeyClient.FromClient(new KeyClient(VaultUri, new FakeCredential("test-token"), Options(new KeyClientOptions())));

    internal KeyVaultCertificateClient Certificates() =>
        KeyVaultCertificateClient.FromClient(new CertificateClient(VaultUri, new FakeCredential("test-token"), Options(new CertificateClientOptions())));

    internal static HttpResponseMessage Json(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        FakeHttpHandler.Answer(status, json, ("Content-Type", "application/json"));
}
