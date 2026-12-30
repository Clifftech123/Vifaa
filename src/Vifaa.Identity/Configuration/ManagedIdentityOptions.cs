namespace Vifaa.Identity;

/// <summary>Which user-assigned managed identity the application signs in with. Set one of the two values.</summary>
/// <remarks>
/// These options are not needed for the system-assigned identity: call <c>AddManagedIdentity()</c> without them.
/// Neither value is a secret.
/// </remarks>
public class ManagedIdentityOptions {
    /// <summary>
    /// The client ID of the identity, such as <c>11111111-1111-1111-1111-111111111111</c>. It is not the object
    /// (principal) ID, which is the one that role assignments use.
    /// </summary>
    public string? ClientId { get; set; }

    /// <summary>
    /// The Azure resource ID of the identity. It starts with <c>/subscriptions/</c> and ends with
    /// <c>/providers/Microsoft.ManagedIdentity/userAssignedIdentities/</c> and the name of the identity.
    /// </summary>
    public string? ResourceId { get; set; }

    /// <summary>
    /// The <see cref="Validate"/> operation checks that exactly one value is set and that it is well formed. It does
    /// not check that the identity exists.
    /// </summary>
    /// <exception cref="ArgumentException">Neither value is set, both are, or the value is not valid.</exception>
    public void Validate() {
        var hasClientId = !string.IsNullOrWhiteSpace(ClientId);
        if (hasClientId && !string.IsNullOrWhiteSpace(ResourceId))
            throw new ArgumentException("Set either ClientId or ResourceId, not both.");
        // A missing setting must not quietly turn into the system-assigned identity, which has other permissions.
        if (!hasClientId && string.IsNullOrWhiteSpace(ResourceId))
            throw new ArgumentException(
                "Set ClientId or ResourceId. For the system-assigned identity, call AddManagedIdentity() without options.");

        if (hasClientId && !ManagedIdentityValues.TryGetClientId(ClientId, out _))
            throw new ArgumentException("ClientId must be a GUID, such as 11111111-1111-1111-1111-111111111111.");
        if (!hasClientId && !ManagedIdentityValues.TryGetResourceId(ResourceId, out _))
            throw new ArgumentException("ResourceId must be the full Azure resource ID of a user-assigned managed identity: " +
                "/subscriptions/.../resourceGroups/.../providers/Microsoft.ManagedIdentity/userAssignedIdentities/...");
    }
}
