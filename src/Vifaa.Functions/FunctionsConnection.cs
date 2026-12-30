using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Vifaa.Functions;

/// <summary>
/// A named connection read from the app's settings, in the form Azure Functions uses for its triggers and
/// bindings. It is either one setting that holds a connection string, or a group of settings for a connection
/// that signs in with Microsoft Entra ID, such as <c>Orders__fullyQualifiedNamespace</c>.
/// </summary>
/// <remarks>A connection string is a secret. <see cref="ToString"/> and JSON serialization leave it out.</remarks>
public sealed class FunctionsConnection {
    private readonly IConfigurationSection _section;

    internal FunctionsConnection(IConfigurationSection section, string? connectionString, TokenCredential? credential) {
        _section = section;
        ConnectionString = connectionString;
        Credential = credential;
    }

    /// <summary>The name of the connection.</summary>
    public string Name => _section.Path;

    /// <summary>
    /// <c>true</c> when the connection signs in with <see cref="Credential"/>, and <c>false</c> when it has a
    /// <see cref="ConnectionString"/>.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Credential))]
    [MemberNotNullWhen(false, nameof(ConnectionString))]
    public bool IsIdentityBased => Credential != null;

    /// <summary>The connection string, or <c>null</c> for an identity-based connection.</summary>
    [JsonIgnore]
    public string? ConnectionString { get; }

    /// <summary>
    /// The credential of an identity-based connection, or <c>null</c> for a connection string. It is a
    /// <see cref="ManagedIdentityCredential"/> when the <c>credential</c> setting is <c>managedidentity</c>, and a
    /// <see cref="DefaultAzureCredential"/> when that setting is absent, so local development uses your own sign-in.
    /// </summary>
    [JsonIgnore]
    public TokenCredential? Credential { get; }

    /// <summary>
    /// The <see cref="GetSetting"/> operation reads one setting of an identity-based connection, such as
    /// <c>fullyQualifiedNamespace</c> for Service Bus and Event Hubs.
    /// </summary>
    /// <param name="key">The part of the setting name after the connection name. Case does not matter.</param>
    /// <returns>The value of the setting.</returns>
    /// <exception cref="ArgumentException"><paramref name="key"/> is empty or white space.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">
    /// The setting is missing or empty, or the connection is a connection string.
    /// </exception>
    public string GetSetting(string key) {
        Guard.NotBlank(key, nameof(key));
        return Find(key) ?? throw Missing(key);
    }

    /// <summary>
    /// The <see cref="GetEndpoint"/> operation reads an address of an identity-based connection, such as
    /// <c>serviceUri</c> or <c>accountEndpoint</c>. When <c>blobServiceUri</c>, <c>queueServiceUri</c> or
    /// <c>tableServiceUri</c> is absent, <c>serviceUri</c> is read instead, as Azure Functions does.
    /// </summary>
    /// <param name="key">The part of the setting name after the connection name. The default is <c>serviceUri</c>.</param>
    /// <returns>The HTTPS address.</returns>
    /// <exception cref="ArgumentException"><paramref name="key"/> is empty or white space.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">
    /// The setting is missing, is not an HTTPS address, or holds credentials, a query or a fragment, or the
    /// connection is a connection string.
    /// </exception>
    public Uri GetEndpoint(string key = "serviceUri") {
        Guard.NotBlank(key, nameof(key));
        var isStorageKey = key.Equals("blobServiceUri", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("queueServiceUri", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("tableServiceUri", StringComparison.OrdinalIgnoreCase);
        var value = Find(key) ?? (isStorageKey ? Find("serviceUri") : null) ?? throw Missing(key);

        // The value is never put in the message: an address can carry a SAS token.
        if (!Uri.TryCreate(value, UriKind.Absolute, out var endpoint) || endpoint.Scheme != Uri.UriSchemeHttps ||
            endpoint.UserInfo.Length != 0 || endpoint.Query.Length != 0 || endpoint.Fragment.Length != 0)
            throw new InvalidOperationException(
                $"Setting '{Name}__{key}' must be an HTTPS address without credentials, a query or a fragment.");
        return endpoint;
    }

    /// <summary>The <see cref="ToString"/> operation returns the name of the connection, never a secret.</summary>
    /// <returns>The <see cref="Name"/>.</returns>
    public override string ToString() => Name;

    private string? Find(string key) {
        if (!IsIdentityBased)
            throw new InvalidOperationException(
                $"Connection '{Name}' is a connection string, so it has no separate settings. Check IsIdentityBased first.");
        var value = _section[key];
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private InvalidOperationException Missing(string key) =>
        new($"Setting '{Name}__{key}' is missing for connection '{Name}'.");
}
