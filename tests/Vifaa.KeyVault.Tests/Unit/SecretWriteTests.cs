using System.Net;
using Bogus;
using System.Text.Json;
using Vifaa.KeyVault.Tests.TestData;

namespace Vifaa.KeyVault.Tests.Unit;

/// <summary>Writing and managing secrets: the real client and SDK against a recorded transport.</summary>
[Trait("Category", "Unit")]
public class SecretWriteTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20270101) };

    private static string SecretJson(string name, string version, string? value = null) {
        var valuePart = value == null ? "" : $"\"value\":\"{value}\",";
        return "{\"id\":\"https://contoso.vault.azure.net/secrets/" + name + "/" + version + "\"," + valuePart +
            "\"attributes\":{\"enabled\":true},\"tags\":{\"team\":\"core\"}}";
    }

    [Fact]
    public async Task SettingASecretSendsItsValueAndSettings() {
        var value = _faker.Internet.Password(24);
        var vault = new FakeVault(_ => FakeVault.Json(SecretJson("db", "v3", value)));
        var expires = new DateTimeOffset(2030, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var version = await vault.Secrets().SetSecretAsync("db", value,
            new KeyVaultSecretSettings { ContentType = "text/plain", ExpiresOn = expires, Tags = new Dictionary<string, string> { ["team"] = "core" } });

        var request = vault.Sent.Single();
        Assert.Equal(("PUT", "/secrets/db"), (request.Method.Method, request.Uri.AbsolutePath));
        var body = JsonDocument.Parse(request.Body!).RootElement;
        Assert.Equal((value, "text/plain", "core"), (body.GetProperty("value").GetString(), body.GetProperty("contentType").GetString(),
            body.GetProperty("tags").GetProperty("team").GetString()));
        Assert.Equal(expires.ToUnixTimeSeconds(), body.GetProperty("attributes").GetProperty("exp").GetInt64());
        Assert.Equal(("db", "v3"), (version.Name, version.Version));
    }

    [Fact]
    public async Task AFailedWriteNeverShowsTheValue() {
        var value = _faker.Internet.Password(24);
        var vault = new FakeVault(_ => FakeVault.Json("""{"error":{"code":"Forbidden","message":"no"}}""", HttpStatusCode.Forbidden));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => vault.Secrets().SetSecretAsync("db", value));

        Assert.Equal((403, "Forbidden"), (error.StatusCode, error.ErrorCode));
        Assert.DoesNotContain(value, error.ToString());
    }

    [Fact]
    public async Task UpdatingChangesOnlyTheGivenSettings() {
        var vault = new FakeVault(_ => FakeVault.Json(SecretJson("db", "v3")));

        await vault.Secrets().UpdateSecretPropertiesAsync("db", "v3", new KeyVaultSecretSettings { Enabled = false });
        await Assert.ThrowsAsync<ArgumentException>(() => vault.Secrets().UpdateSecretPropertiesAsync("db", "", new KeyVaultSecretSettings { ContentType = "x" }));

        Assert.Equal(("PATCH", "/secrets/db/v3"), (vault.Sent.Single().Method.Method, vault.Sent.Single().Uri.AbsolutePath));
        var first = JsonDocument.Parse(vault.Sent[0].Body!).RootElement;
        Assert.False(first.GetProperty("attributes").GetProperty("enabled").GetBoolean());
        Assert.False(first.TryGetProperty("contentType", out _));
    }

    [Fact]
    public async Task DeletingReturnsTheDeletedSecret() {
        var vault = new FakeVault(_ => FakeVault.Json("""
            {"id":"https://contoso.vault.azure.net/secrets/db/v3","recoveryId":"https://contoso.vault.azure.net/deletedsecrets/db",
             "deletedDate":1767225600,"scheduledPurgeDate":1769817600,"attributes":{"enabled":true}}
            """));

        var deleted = await vault.Secrets().DeleteSecretAsync("db");

        Assert.Equal(("DELETE", "/secrets/db"), (vault.Sent[0].Method.Method, vault.Sent[0].Uri.AbsolutePath));
        Assert.Equal(("db", DateTimeOffset.FromUnixTimeSeconds(1767225600)), (deleted.Name, deleted.DeletedOn!.Value));
    }

    [Fact]
    public async Task ABackupGoesBackAsItCame() {
        var backup = _faker.Random.Bytes(48);
        var encoded = Convert.ToBase64String(backup).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var vault = new FakeVault(request => request.RequestUri!.AbsolutePath.EndsWith("/backup")
            ? FakeVault.Json($$"""{"value":"{{encoded}}"}""")
            : FakeVault.Json(SecretJson("db", "v3")));
        var client = vault.Secrets();

        var saved = await client.BackupSecretAsync("db");
        var restored = await client.RestoreSecretBackupAsync(saved);

        Assert.Equal(backup, saved);
        Assert.Equal(("POST", "/secrets/restore"), (vault.Sent[1].Method.Method, vault.Sent[1].Uri.AbsolutePath));
        Assert.Equal(encoded, JsonDocument.Parse(vault.Sent[1].Body!).RootElement.GetProperty("value").GetString());
        Assert.Equal("v3", restored.Version);
        await Assert.ThrowsAsync<ArgumentException>(() => client.RestoreSecretBackupAsync([]));
    }

    [Fact]
    public async Task SettingsAreCheckedBeforeAnyRequest() {
        var vault = new FakeVault(_ => FakeVault.Json("{}"));
        var tooManyTags = Enumerable.Range(0, 16).ToDictionary(index => $"t{index}", index => "x");
        var now = DateTimeOffset.UtcNow;

        await Assert.ThrowsAsync<ArgumentException>(() => vault.Secrets().SetSecretAsync("db", "v", new KeyVaultSecretSettings { Tags = tooManyTags }));
        await Assert.ThrowsAsync<ArgumentException>(() => vault.Secrets().SetSecretAsync("db", "v", new KeyVaultSecretSettings { NotBefore = now, ExpiresOn = now }));
        await Assert.ThrowsAsync<ArgumentNullException>(() => vault.Secrets().SetSecretAsync("db", null!));
        Assert.Empty(vault.Http.Requests);
    }
}
