using Microsoft.Extensions.Hosting;
using Vifaa.Functions;

namespace Vifaa;

/// <summary>Adds Vifaa to the builder of a Functions app, such as <c>FunctionsApplication.CreateBuilder(args)</c>.</summary>
public static class FunctionsHostApplicationBuilderExtensions {
    /// <summary>
    /// The <see cref="AddVifaa"/> operation starts a Vifaa registration whose shared storage account comes from a
    /// connection string in the app's settings. Blobs, Queues, Tables and Files use it.
    /// </summary>
    /// <param name="builder">The builder of the application.</param>
    /// <param name="storageConnectionName">The name of the setting that holds the storage connection string.</param>
    /// <param name="configure">Optional. Sets other shared values, such as the retry settings.</param>
    /// <returns>A <see cref="VifaaBuilder"/> that the service packages add their clients to.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="builder"/> or <paramref name="storageConnectionName"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentException">The name is empty or is not a name, or a shared setting is invalid.</exception>
    /// <exception cref="InvalidOperationException">
    /// The connection is missing or invalid, or it is identity-based. The shared storage settings cannot sign in
    /// with an identity; use <see cref="FunctionsConnectionBuilderExtensions.AddClientFromConnection{TClient}"/>.
    /// </exception>
    public static VifaaBuilder AddVifaa(this IHostApplicationBuilder builder, string storageConnectionName,
        Action<VifaaOptions>? configure = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));

        var connection = FunctionsConnectionReader.Read(builder.Configuration, storageConnectionName);
        if (connection.IsIdentityBased)
            throw new InvalidOperationException(
                $"Connection '{connection.Name}' is identity-based, and the shared storage settings need a connection string. " +
                "Register the SDK client with AddClientFromConnection instead.");

        return builder.Services.AddVifaa(options => {
            options.Storage = StorageOptions.CreateFromConnectionString(connection.ConnectionString);
            configure?.Invoke(options);
        });
    }
}
