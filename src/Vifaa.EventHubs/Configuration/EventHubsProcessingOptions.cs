namespace Vifaa.EventHubs;

/// <summary>
/// Which event hub to read, and which blob container keeps the checkpoints. Set one of the two ways to connect to
/// each of them.
/// </summary>
/// <remarks>A connection string is a secret. Keep it out of source control.</remarks>
public class EventHubsProcessingOptions {
    /// <summary>The connection string of the namespace or of the event hub.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// The host of the namespace, such as <c>contoso.servicebus.windows.net</c>. The application signs in with
    /// <c>DefaultAzureCredential</c>, which uses managed identity in Azure, unless <c>Vifaa.Identity</c> sets up
    /// another credential.
    /// </summary>
    public string? FullyQualifiedNamespace { get; set; }

    /// <summary>
    /// The name of the event hub. It can be left out when <see cref="ConnectionString"/> names the event hub.
    /// </summary>
    public string? EventHubName { get; set; }

    /// <summary>
    /// The consumer group to read as. Each group has its own checkpoints, so each application that needs every
    /// event uses its own. The default is <c>$Default</c>, which every event hub has.
    /// </summary>
    public string ConsumerGroup { get; set; } = "$Default";

    /// <summary>
    /// The address of the blob container for the checkpoints, such as
    /// <c>https://contoso.blob.core.windows.net/order-checkpoints</c>. The container must exist. The application
    /// signs in with <c>DefaultAzureCredential</c>, which uses managed identity in Azure, unless <c>Vifaa.Identity</c> sets up
    /// another credential.
    /// </summary>
    public Uri? CheckpointContainerUri { get; set; }

    /// <summary>
    /// The connection string of the storage account for the checkpoints. Set <see cref="CheckpointContainerName"/>
    /// with it.
    /// </summary>
    public string? CheckpointConnectionString { get; set; }

    /// <summary>
    /// The name of the blob container for the checkpoints, used with <see cref="CheckpointConnectionString"/>. The
    /// container must exist.
    /// </summary>
    public string? CheckpointContainerName { get; set; }

    /// <summary>
    /// The <see cref="Validate"/> operation checks that the event hub, the consumer group and the checkpoint
    /// container are set, with exactly one way to connect to each service.
    /// </summary>
    /// <exception cref="ArgumentException">A value is missing or not valid, or two ways to connect are set.</exception>
    public void Validate() {
        EventHubsConnectionValidator.Validate(ConnectionString, FullyQualifiedNamespace, EventHubName);
        Guard.NotBlank(ConsumerGroup, nameof(ConsumerGroup));

        if ((CheckpointContainerUri == null) == string.IsNullOrWhiteSpace(CheckpointConnectionString))
            throw new ArgumentException("Set either CheckpointContainerUri, or CheckpointConnectionString with CheckpointContainerName.");

        if (CheckpointContainerUri != null) {
            if (!string.IsNullOrWhiteSpace(CheckpointContainerName))
                throw new ArgumentException("CheckpointContainerUri already names the container, so leave CheckpointContainerName unset.");
            if (!IsContainerAddress(CheckpointContainerUri))
                throw new ArgumentException("Set CheckpointContainerUri to the HTTPS address of a blob container, without a token.");
            return;
        }

        Guard.ResourceName(CheckpointContainerName!, nameof(CheckpointContainerName));
        try {
            _ = new BlobContainerClient(CheckpointConnectionString, CheckpointContainerName);
        }
        // The inner error is left out, so that nothing from the connection string reaches a log.
        catch (Exception error) when (error is ArgumentException || error is FormatException) {
            throw new ArgumentException("CheckpointConnectionString is not a valid storage connection string.");
        }
    }

    private static bool IsContainerAddress(Uri address) {
        if (!address.IsAbsoluteUri || address.Scheme != Uri.UriSchemeHttps ||
            address.UserInfo.Length != 0 || address.Query.Length != 0 || address.Fragment.Length != 0)
            return false;
        var parts = new BlobUriBuilder(address);
        return !string.IsNullOrEmpty(parts.BlobContainerName) && string.IsNullOrEmpty(parts.BlobName);
    }
}
