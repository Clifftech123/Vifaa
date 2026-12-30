using Microsoft.Extensions.DependencyInjection;
using Vifaa.Identity;

namespace Vifaa;

/// <summary>Sets up how the Vifaa clients of an application sign in to Azure.</summary>
/// <remarks>
/// <para>
/// The sign-in is used by every client that is given an address and no secret, such as a <c>VaultUri</c>. A
/// connection string, an account key, a SAS token or an Azure SDK client that the application configured wins over it.
/// </para>
/// <para>
/// Guide: <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/identity.md"/>
/// </para>
/// </remarks>
public static class IdentityBuilderExtensions {
    /// <summary>
    /// The <see cref="AddManagedIdentity"/> operation makes the Vifaa clients sign in with the managed identity of
    /// the Azure resource that runs the application. Without <paramref name="configure"/> that is the
    /// system-assigned identity; with it, the user-assigned identity it names. Use this for applications that run
    /// in Azure.
    /// </summary>
    /// <param name="builder">
    /// The builder returned by <c>AddVifaa</c>.
    /// </param>
    /// <param name="configure">
    /// Optional. Names a user-assigned identity by its client ID or its resource ID.
    /// </param>
    /// <returns>
    /// The same builder, so further services can be added.
    /// </returns>
    /// <remarks>
    /// <para>
    /// Call it before <c>AddBlobStorage()</c>, <c>AddQueueStorage()</c>, <c>AddTableStorage()</c> and
    /// <c>AddDataLakeStorage()</c>, which check their settings at once. For the other services the order does not matter.
    /// </para>
    /// <para>
    /// No request is sent here. If the identity does not exist or has no access, the first request of a client
    /// throws an <see cref="AzureServiceException"/>.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="builder"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="configure"/> sets no identity, sets it in two ways, or sets a value that is not valid.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The application already set up a sign-in.
    /// </exception>
    public static VifaaBuilder AddManagedIdentity(this VifaaBuilder builder, Action<ManagedIdentityOptions>? configure = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        ManagedIdentityOptions? options = null;
        if (configure != null) {
            options = new ManagedIdentityOptions();
            configure(options);
        }
        return builder.AddCredential(CredentialFactory.CreateManagedIdentity(options));
    }

    /// <summary>
    /// The <see cref="AddDeveloperSignIn"/> operation makes the Vifaa clients sign in as the developer, with the
    /// account that is signed in to Visual Studio, the Azure CLI, Azure PowerShell or the Azure Developer CLI. They
    /// are tried in that order. Use this on a development computer only.
    /// </summary>
    /// <param name="builder">
    /// The builder returned by <c>AddVifaa</c>.
    /// </param>
    /// <returns>
    /// The same builder, so further services can be added.
    /// </returns>
    /// <remarks>
    /// <para>
    /// Choose between this and <see cref="AddManagedIdentity"/> with the environment of the application, for example
    /// <c>builder.Environment.IsDevelopment()</c>. Vifaa never chooses for you.
    /// </para>
    /// <para>
    /// Call it before <c>AddBlobStorage()</c>, <c>AddQueueStorage()</c>, <c>AddTableStorage()</c> and
    /// <c>AddDataLakeStorage()</c>, which check their settings at once. For the other services the order does not matter.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="builder"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The application already set up a sign-in.
    /// </exception>
    public static VifaaBuilder AddDeveloperSignIn(this VifaaBuilder builder) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        return builder.AddCredential(CredentialFactory.CreateDeveloper());
    }

    private static VifaaBuilder AddCredential(this VifaaBuilder builder, TokenCredential credential) {
        // Ignoring one of two sign-ins could run production as a developer, so this fails instead.
        if (RegisteredCredential.IsRegistered(builder.Services))
            throw new InvalidOperationException(
                "A sign-in is already set up. Call AddManagedIdentity or AddDeveloperSignIn once for each application.");
        // One instance for all clients, because each credential keeps its own cache of tokens.
        builder.Services.AddKeyedSingleton(RegisteredCredential.ServiceKey, credential);
        return builder;
    }
}
