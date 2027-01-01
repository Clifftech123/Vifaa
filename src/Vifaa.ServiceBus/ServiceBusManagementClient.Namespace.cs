namespace Vifaa.ServiceBus;

public partial class ServiceBusManagementClient {
    /// <inheritdoc/>
    public Task<NamespaceProperties> GetNamespacePropertiesAsync(CancellationToken cancellationToken = default) =>
        SendAsync(() => _administrationClient.GetNamespacePropertiesAsync(cancellationToken), "Failed to get the namespace properties.");
}
