using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Bogus;
using Vifaa.KeyVault.Tests.TestData;

namespace Vifaa.KeyVault.Tests.Unit;

/// <summary>Keys and cryptography: the real client and SDK against a recorded transport.</summary>
[Trait("Category", "Unit")]
public class KeyTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20270101) };

    private static string Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static string KeyJson(string name, string version, RSA? rsa = null) {
        var parameters = (rsa ?? RSA.Create(2048)).ExportParameters(false);
        return $$$"""
            {"key":{"kid":"https://contoso.vault.azure.net/keys/{{{name}}}/{{{version}}}","kty":"RSA",
             "key_ops":["encrypt","decrypt","sign","verify"],"n":"{{{Url(parameters.Modulus!)}}}","e":"{{{Url(parameters.Exponent!)}}}"},
             "attributes":{"enabled":true,"exportable":false},"tags":{"team":"core"}}
            """;
    }

    [Fact]
    public async Task AnRsaKeyIsCreatedWithItsSizeAndOperations() {
        var vault = new FakeVault(_ => FakeVault.Json(KeyJson("signing", "v1")));

        var key = await vault.Keys().CreateKeyAsync("signing", KeyVaultKeyType.RsaHsm,
            new KeyVaultKeySettings { KeySize = 3072, Operations = KeyVaultKeyOperations.Sign | KeyVaultKeyOperations.Verify });

        var request = vault.Sent.Single();
        Assert.Equal(("POST", "/keys/signing/create"), (request.Method.Method, request.Uri.AbsolutePath));
        var body = JsonDocument.Parse(request.Body!).RootElement;
        Assert.Equal(("RSA-HSM", 3072), (body.GetProperty("kty").GetString(), body.GetProperty("key_size").GetInt32()));
        Assert.Equal(["sign", "verify"], body.GetProperty("key_ops").EnumerateArray().Select(operation => operation.GetString()));
        Assert.Equal(("signing", "v1", "RSA"), (key.Name, key.Version, key.KeyType));
        Assert.Equal(KeyVaultKeyOperations.Encrypt | KeyVaultKeyOperations.Decrypt | KeyVaultKeyOperations.Sign | KeyVaultKeyOperations.Verify, key.Operations);
        Assert.NotNull(key.PublicKey);
    }

    [Fact]
    public async Task AnEllipticCurveKeyNamesItsCurve() {
        var vault = new FakeVault(_ => FakeVault.Json(KeyJson("ec", "v1")));

        await vault.Keys().CreateKeyAsync("ec", KeyVaultKeyType.Ec, new KeyVaultKeySettings { CurveName = "P-384" });

        var body = JsonDocument.Parse(vault.Sent.Single().Body!).RootElement;
        Assert.Equal(("EC", "P-384"), (body.GetProperty("kty").GetString(), body.GetProperty("crv").GetString()));
    }

    [Theory]
    [InlineData(KeyVaultKeyType.Rsa, 1024, null)]
    [InlineData(KeyVaultKeyType.Rsa, null, "P-256")]
    [InlineData(KeyVaultKeyType.Ec, 2048, null)]
    [InlineData(KeyVaultKeyType.Ec, null, "P-999")]
    [InlineData(KeyVaultKeyType.OctHsm, 512, null)]
    public async Task SettingsThatDoNotFitTheKeyTypeAreRejected(KeyVaultKeyType keyType, int? size, string? curve) {
        var vault = new FakeVault(_ => FakeVault.Json("{}"));

        await Assert.ThrowsAsync<ArgumentException>(() => vault.Keys().CreateKeyAsync("k", keyType, new KeyVaultKeySettings { KeySize = size, CurveName = curve }));

        Assert.Empty(vault.Http.Requests);
    }

    [Fact]
    public async Task EncryptingWithTheCachedPublicKeyCanBeDecryptedByThePrivateKey() {
        using var rsa = RSA.Create(2048);
        var vault = new FakeVault(_ => FakeVault.Json(KeyJson("data", "v7", rsa)));
        var plaintext = Encoding.UTF8.GetBytes(_faker.Lorem.Word());

        var result = await vault.Keys().EncryptAsync("data", plaintext);

        Assert.Equal(plaintext, rsa.Decrypt(result.Value, RSAEncryptionPadding.OaepSHA256));
        Assert.Equal("v7", result.KeyVersion);
    }

    [Fact]
    public async Task DecryptingRunsInTheVaultForTheGivenVersion() {
        var plaintext = _faker.Random.Bytes(16);
        var vault = new FakeVault(request => request.Method == HttpMethod.Post
            ? FakeVault.Json($$"""{"kid":"https://contoso.vault.azure.net/keys/data/v7","value":"{{Url(plaintext)}}"}""")
            : FakeVault.Json("""{"error":{"code":"Forbidden","message":"no get"}}""", HttpStatusCode.Forbidden));

        var decrypted = await vault.Keys().DecryptAsync("data", [1, 2, 3], KeyVaultEncryptionAlgorithm.RsaOaep, "v7");

        var request = vault.Sent.Last();
        Assert.Equal("/keys/data/v7/decrypt", request.Uri.AbsolutePath);
        Assert.Equal("RSA-OAEP", JsonDocument.Parse(request.Body!).RootElement.GetProperty("alg").GetString());
        Assert.Equal(plaintext, decrypted);
    }

    [Fact]
    public async Task SigningReturnsTheSignatureAndVersion() {
        var signature = _faker.Random.Bytes(256);
        var vault = new FakeVault(request => request.Method == HttpMethod.Post
            ? FakeVault.Json($$"""{"kid":"https://contoso.vault.azure.net/keys/signing/v2","value":"{{Url(signature)}}"}""")
            : FakeVault.Json("""{"error":{"code":"Forbidden","message":"no get"}}""", HttpStatusCode.Forbidden));

        var result = await vault.Keys().SignDataAsync("signing", Encoding.UTF8.GetBytes("hello"), KeyVaultSignatureAlgorithm.Ps256);

        var body = JsonDocument.Parse(vault.Sent.Last().Body!).RootElement;
        Assert.Equal("PS256", body.GetProperty("alg").GetString());
        Assert.Equal(SHA256.HashData(Encoding.UTF8.GetBytes("hello")), Convert.FromBase64String(Pad(body.GetProperty("value").GetString()!)));
        Assert.Equal(signature, result.Value);
        Assert.Equal("v2", result.KeyVersion);
    }

    [Fact]
    public async Task DeletedKeysAndRotationPoliciesAreRead() {
        var vault = new FakeVault(request => request.RequestUri!.AbsolutePath.EndsWith("/rotationpolicy")
            ? FakeVault.Json("""{"lifetimeActions":[{"trigger":{"timeBeforeExpiry":"P30D"},"action":{"type":"Rotate"}}],"attributes":{"expiryTime":"P1Y"}}""")
            : FakeVault.Json("""
                {"recoveryId":"https://contoso.vault.azure.net/deletedkeys/old","deletedDate":1767225600,
                 "key":{"kid":"https://contoso.vault.azure.net/keys/old/v1","kty":"EC"},"attributes":{"enabled":true}}
                """));
        var client = vault.Keys();

        var deleted = await client.GetDeletedKeyAsync("old");
        var policy = await client.GetKeyRotationPolicyAsync("old");

        Assert.Equal(("old", "EC"), (deleted.Name, deleted.KeyType));
        Assert.Equal("P1Y", policy.ExpiresIn);
        Assert.Equal(["/deletedkeys/old", "/keys/old/rotationpolicy"], vault.Sent.Select(request => request.Uri.AbsolutePath));
    }

    [Fact]
    public async Task UpdatingNeedsAVersionAndKeepsSizeFixed() {
        var vault = new FakeVault(_ => FakeVault.Json(KeyJson("k", "v1")));

        await vault.Keys().UpdateKeyPropertiesAsync("k", "v1", new KeyVaultKeySettings { Enabled = false, Operations = KeyVaultKeyOperations.Verify });
        await Assert.ThrowsAsync<ArgumentException>(() => vault.Keys().UpdateKeyPropertiesAsync("k", "v1", new KeyVaultKeySettings { KeySize = 4096 }));

        var body = JsonDocument.Parse(vault.Sent.Single().Body!).RootElement;
        Assert.Equal(("PATCH", "/keys/k/v1"), (vault.Sent.Single().Method.Method, vault.Sent.Single().Uri.AbsolutePath));
        Assert.Equal(["verify"], body.GetProperty("key_ops").EnumerateArray().Select(operation => operation.GetString()));
        Assert.False(body.GetProperty("attributes").GetProperty("enabled").GetBoolean());
    }

    [Fact]
    public async Task RandomBytesAreLimited() {
        var vault = new FakeVault(_ => FakeVault.Json("""{"value":"AQID"}"""));

        Assert.Equal([1, 2, 3], await vault.Keys().GetRandomBytesAsync(3));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => vault.Keys().GetRandomBytesAsync(129));
    }

    private static string Pad(string base64Url) {
        var text = base64Url.Replace('-', '+').Replace('_', '/');
        return text.PadRight(text.Length + (4 - text.Length % 4) % 4, '=');
    }
}
