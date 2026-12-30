using Microsoft.Extensions.DependencyInjection;
using Azure.Communication.Email;
using Vifaa.CommunicationServices;

namespace Vifaa;

/// <summary>Adds Communication Services email to a Vifaa registration.</summary>
public static class CommunicationEmailBuilderExtensions {
    /// <summary>
    /// Registers <see cref="ICommunicationEmailClient"/> as a singleton. Only the first call counts; a later one is ignored. It
    /// connects with the settings from <paramref name="configure"/>, or with an Azure SDK client that is registered
    /// or made by <paramref name="factory"/>. An SDK client wins over the settings, and keeps its own retry
    /// settings: by default the SDK retries a failed send.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the service.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddCommunicationEmail(this VifaaBuilder builder, Action<CommunicationEmailOptions>? configure = null,
        Func<IServiceProvider, EmailClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        CommunicationEmailOptions? options = null;
        if (configure != null) {
            options = new CommunicationEmailOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<EmailClient, ICommunicationEmailClient>(factory, CommunicationEmailClient.FromClient,
            options == null ? null : retry => new CommunicationEmailClient(options, retry),
            "Set the connection in AddCommunicationEmail(options => ...), or register an EmailClient.");
    }
}
