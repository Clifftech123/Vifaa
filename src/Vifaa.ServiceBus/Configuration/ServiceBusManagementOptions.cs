namespace Vifaa.ServiceBus;

/// <summary>The Service Bus namespace that <see cref="IServiceBusManagementClient"/> manages.</summary>
public class ServiceBusManagementOptions {
    /// <summary>A connection string with the <c>Manage</c> right. Leave it empty to sign in with an identity instead.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>The namespace, such as <c>contoso.servicebus.windows.net</c>, to sign in to with an identity.</summary>
    public string? FullyQualifiedNamespace { get; set; }

    /// <summary>Checks that exactly one way to connect is set.</summary>
    /// <exception cref="ArgumentException">Both or neither of the settings are set.</exception>
    public void Validate() {
        if (string.IsNullOrWhiteSpace(ConnectionString) == string.IsNullOrWhiteSpace(FullyQualifiedNamespace))
            throw new ArgumentException("Set either ConnectionString or FullyQualifiedNamespace.");
    }
}
