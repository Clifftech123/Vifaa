namespace Vifaa.EventHubs;

/// <summary>Which event hub to send to, and how to reach it. Set one of the two ways to connect.</summary>
/// <remarks>A connection string is a secret. Keep it out of source control.</remarks>
public class EventHubsSendingOptions {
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
    /// The <see cref="Validate"/> operation checks that the event hub and exactly one way to connect are set.
    /// </summary>
    /// <exception cref="ArgumentException">A value is missing or not valid, or both ways to connect are set.</exception>
    public void Validate() => EventHubsConnectionValidator.Validate(ConnectionString, FullyQualifiedNamespace, EventHubName);
}
