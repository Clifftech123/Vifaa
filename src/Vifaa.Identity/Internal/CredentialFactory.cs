namespace Vifaa.Identity.Internal;

/// <summary>Creates the credentials. None of them signs in until a client sends its first request.</summary>
internal static class CredentialFactory {
    /// <summary>Creates a managed identity credential. Null options mean the system-assigned identity.</summary>
    // Microsoft advises one specific credential in production over DefaultAzureCredential, which tries several:
    // https://learn.microsoft.com/dotnet/azure/sdk/authentication/best-practices
    internal static TokenCredential CreateManagedIdentity(ManagedIdentityOptions? options) {
        if (options == null) return new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);

        options.Validate();
        if (ManagedIdentityValues.TryGetClientId(options.ClientId, out var clientId))
            return new ManagedIdentityCredential(ManagedIdentityId.FromUserAssignedClientId(clientId.ToString()));
        ManagedIdentityValues.TryGetResourceId(options.ResourceId, out var resourceId);
        return new ManagedIdentityCredential(ManagedIdentityId.FromUserAssignedResourceId(resourceId!));
    }

    /// <summary>Creates a credential that only knows the tools a developer signs in with.</summary>
    // Visual Studio Code is left out: its credential needs the separate Azure.Identity.Broker package.
    internal static TokenCredential CreateDeveloper() => new ChainedTokenCredential(
        new VisualStudioCredential(),
        new AzureCliCredential(),
        new AzurePowerShellCredential(),
        new AzureDeveloperCliCredential());
}
