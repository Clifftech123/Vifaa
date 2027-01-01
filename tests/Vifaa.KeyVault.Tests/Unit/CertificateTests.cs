using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Azure.Security.KeyVault.Certificates;
using Vifaa.KeyVault.Tests.TestData;

namespace Vifaa.KeyVault.Tests.Unit;

/// <summary>Certificates, issuers and contacts: the real client and SDK against a recorded transport.</summary>
[Trait("Category", "Unit")]
public class CertificateTests {
    private static byte[] SelfSigned(out string thumbprint) {
        using var rsa = RSA.Create(2048);
        var request = new CertificateRequest("CN=contoso", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddDays(1));
        thumbprint = certificate.Thumbprint;
        return certificate.Export(X509ContentType.Cert);
    }

    private static string Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static string CertificateJson(byte[] cer, string thumbprint) => $$$"""
        {"id":"https://contoso.vault.azure.net/certificates/web/v1","kid":"https://contoso.vault.azure.net/keys/web/v1",
         "sid":"https://contoso.vault.azure.net/secrets/web/v1","x5t":"{{{Url(Convert.FromHexString(thumbprint))}}}",
         "cer":"{{{Convert.ToBase64String(cer)}}}","attributes":{"enabled":true},"tags":{"env":"prod"}}
        """;

    [Fact]
    public async Task ACreateThatIsNotAwaitedReturnsThePendingState() {
        var vault = new FakeVault(_ => FakeVault.Json("""
            {"id":"https://contoso.vault.azure.net/certificates/web/pending","status":"inProgress","issuer":{"name":"Unknown"},"csr":"AQID",
             "cancellation_requested":false}
            """, HttpStatusCode.Accepted));

        var operation = await vault.Certificates().CreateCertificateAsync("web", CertificatePolicy.Default, waitForCompletion: false,
            tags: new Dictionary<string, string> { ["env"] = "prod" });

        var request = vault.Sent.Single();
        Assert.Equal(("POST", "/certificates/web/create"), (request.Method.Method, request.Uri.AbsolutePath));
        Assert.Equal("prod", JsonDocument.Parse(request.Body!).RootElement.GetProperty("tags").GetProperty("env").GetString());
        Assert.Equal(("web", "inProgress", false, "Unknown"), (operation.Name, operation.Status, operation.IsCompleted, operation.IssuerName));
        Assert.Equal([1, 2, 3], operation.Csr);
        Assert.Null(operation.Certificate);
    }

    [Fact]
    public async Task ACertificateCarriesItsThumbprintAndIds() {
        var cer = SelfSigned(out var thumbprint);
        var vault = new FakeVault(_ => FakeVault.Json(CertificateJson(cer, thumbprint)));

        var certificate = await vault.Certificates().GetCertificateAsync("web", "v1");

        Assert.Equal("/certificates/web/v1", vault.Sent.Single().Uri.AbsolutePath);
        Assert.Equal((thumbprint, "v1"), (certificate.Thumbprint, certificate.Version));
        Assert.Equal(new Uri("https://contoso.vault.azure.net/keys/web/v1"), certificate.KeyId);
        Assert.Equal(cer, certificate.Cer);
    }

    [Fact]
    public async Task AFailedImportNeverShowsThePassword() {
        const string password = "pfx-password-123";
        var vault = new FakeVault(_ => FakeVault.Json("""{"error":{"code":"BadParameter","message":"bad pfx"}}""", HttpStatusCode.BadRequest));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => vault.Certificates().ImportCertificateAsync("web", [1, 2, 3], password));

        Assert.Equal((400, "BadParameter"), (error.StatusCode, error.ErrorCode));
        Assert.Equal(password, JsonDocument.Parse(vault.Sent.Single().Body!).RootElement.GetProperty("pwd").GetString());
        Assert.DoesNotContain(password, error.ToString());
    }

    [Fact]
    public async Task ContactsReplaceTheListAndNeedAnEmail() {
        var vault = new FakeVault(_ => FakeVault.Json("""{"contacts":[{"email":"ops@contoso.com","name":"Ops"}]}"""));
        var client = vault.Certificates();

        var stored = await client.SetContactsAsync([new CertificateContact { Email = "ops@contoso.com", Name = "Ops" }]);
        await Assert.ThrowsAsync<ArgumentException>(() => client.SetContactsAsync([new CertificateContact { Name = "no email" }]));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SetContactsAsync([]));

        Assert.Equal(("PUT", "/certificates/contacts"), (vault.Sent.Single().Method.Method, vault.Sent.Single().Uri.AbsolutePath));
        Assert.Equal("ops@contoso.com", Assert.Single(stored).Email);
    }

    [Fact]
    public async Task IssuersAreListed() {
        var vault = new FakeVault(_ => FakeVault.Json("""{"value":[{"id":"https://contoso.vault.azure.net/certificates/issuers/digi","provider":"DigiCert"}]}"""));

        var issuers = new List<IssuerProperties>();
        await foreach (var issuer in vault.Certificates().GetIssuersAsync()) issuers.Add(issuer);

        Assert.Equal(("digi", "DigiCert"), (Assert.Single(issuers).Name, issuers[0].Provider));
    }

    [Fact]
    public async Task DeletingWhatIsAlreadyGoneDoesNothing() {
        var vault = new FakeVault(_ => FakeVault.Json("""{"error":{"code":"NotFound","message":"missing"}}""", HttpStatusCode.NotFound));
        var certificates = vault.Certificates();

        await certificates.DeleteIssuerAsync("digi");
        await certificates.DeleteContactsAsync();
        await certificates.DeleteCertificateOperationAsync("web");

        Assert.Equal(3, vault.Sent.Count);
    }

    [Fact]
    public async Task OtherDeleteFailuresAreReported() {
        var vault = new FakeVault(_ => FakeVault.Json("""{"error":{"code":"Forbidden","message":"no"}}""", HttpStatusCode.Forbidden));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => vault.Certificates().DeleteIssuerAsync("digi"));

        Assert.Equal(403, error.StatusCode);
    }

    [Fact]
    public async Task MergingNeedsTheSignedCertificate() {
        var vault = new FakeVault(_ => FakeVault.Json("{}"));

        await Assert.ThrowsAsync<ArgumentException>(() => vault.Certificates().MergeCertificateAsync("web", []));
        await Assert.ThrowsAsync<ArgumentException>(() => vault.Certificates().MergeCertificateAsync("web", [[]]));
        Assert.Empty(vault.Http.Requests);
    }
}
