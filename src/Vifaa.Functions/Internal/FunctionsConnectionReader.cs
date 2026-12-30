namespace Vifaa.Functions;

/// <summary>Reads a named connection and rejects settings that are wrong. No value is put in an exception.</summary>
internal static class FunctionsConnectionReader {
    internal static FunctionsConnection Read(IConfiguration configuration, string name) {
        Guard.NotBlank(name, nameof(name));
        // A connection string passed here by mistake must not end up in an error message.
        if (name.IndexOf(';') >= 0 || name.IndexOf('=') >= 0)
            throw new ArgumentException("Pass the name of the connection setting, not its value.", nameof(name));

        // The environment variable provider turns "__" into ":", which is how a section is written.
        var section = configuration.GetSection(name.Replace("__", ConfigurationPath.KeyDelimiter));
        var hasValue = !string.IsNullOrWhiteSpace(section.Value);
        var hasSettings = section.GetChildren().Any();

        if (hasValue && hasSettings)
            throw Invalid(name, "has both a value and settings below it. Keep the connection string or the identity settings, not both.");
        if (hasValue) return new FunctionsConnection(section, section.Value, credential: null);
        if (!hasSettings) throw Invalid(name, "was not found in the app's settings.");

        return new FunctionsConnection(section, connectionString: null, CreateCredential(section, name));
    }

    private static TokenCredential CreateCredential(IConfigurationSection section, string name) {
        // Ignoring these would sign in as someone other than the settings ask for.
        if (section["clientSecret"] != null || section["tenantId"] != null)
            throw Invalid(name, "sets clientSecret or tenantId, which are not supported. Create the SDK client with your own credential and register it.");

        var credential = section["credential"];
        var clientId = section["clientId"];
        var resourceId = section["managedIdentityResourceId"];

        if (credential == null) {
            if (clientId != null || resourceId != null)
                throw Invalid(name, "sets clientId or managedIdentityResourceId without credential=managedidentity.");
            return new DefaultAzureCredential();
        }

        if (!credential.Equals("managedidentity", StringComparison.OrdinalIgnoreCase))
            throw Invalid(name, "has an unsupported credential setting. Use managedidentity, or leave it out.");
        if (clientId != null && resourceId != null)
            throw Invalid(name, "sets both clientId and managedIdentityResourceId. Set one.");
        if (clientId != null)
            return new ManagedIdentityCredential(ManagedIdentityId.FromUserAssignedClientId(NotEmpty(clientId, name)));
        if (resourceId != null) {
            if (!NotEmpty(resourceId, name).StartsWith("/subscriptions/", StringComparison.OrdinalIgnoreCase))
                throw Invalid(name, "has a managedIdentityResourceId that does not start with /subscriptions/.");
            return new ManagedIdentityCredential(ManagedIdentityId.FromUserAssignedResourceId(new ResourceIdentifier(resourceId)));
        }
        return new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);
    }

    private static string NotEmpty(string value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw Invalid(name, "has an empty identity setting.") : value;

    private static InvalidOperationException Invalid(string name, string problem) => new($"Connection '{name}' {problem}");
}
