using System.Diagnostics.CodeAnalysis;

namespace Vifaa.Identity.Internal;

/// <summary>Reads the values that name a user-assigned managed identity.</summary>
internal static class ManagedIdentityValues {
    internal static bool TryGetClientId(string? value, out Guid clientId) =>
        Guid.TryParseExact(value?.Trim(), "D", out clientId) && clientId != Guid.Empty;

    internal static bool TryGetResourceId(string? value, [NotNullWhen(true)] out ResourceIdentifier? resourceId) =>
        ResourceIdentifier.TryParse(value?.Trim(), out resourceId) && !string.IsNullOrEmpty(resourceId!.SubscriptionId) &&
        !string.IsNullOrEmpty(resourceId.ResourceGroupName) &&
        resourceId.ResourceType == "Microsoft.ManagedIdentity/userAssignedIdentities";
}
