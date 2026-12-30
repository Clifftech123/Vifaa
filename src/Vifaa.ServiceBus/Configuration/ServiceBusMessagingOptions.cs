namespace Vifaa.ServiceBus;

/// <summary>How to reach a Service Bus namespace. Set one of the two values.</summary>
/// <remarks>A connection string is a secret. Keep it out of source control.</remarks>
public class ServiceBusMessagingOptions {
    /// <summary>The connection string of the namespace.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// The host of the namespace, such as <c>contoso.servicebus.windows.net</c>. The application signs in with
    /// <c>DefaultAzureCredential</c>, which uses managed identity in Azure, unless
    /// <c>Vifaa.Identity</c> sets up another credential.
    /// </summary>
    public string? FullyQualifiedNamespace { get; set; }

    /// <summary>The <see cref="Validate"/> operation checks that exactly one way to connect is set.</summary>
    /// <exception cref="ArgumentException">Neither value is set, or both are.</exception>
    public void Validate() {
        if (string.IsNullOrWhiteSpace(ConnectionString) == string.IsNullOrWhiteSpace(FullyQualifiedNamespace))
            throw new ArgumentException("Set either ConnectionString or FullyQualifiedNamespace.");
    }
}
