namespace Vifaa.EventHubs;

/// <summary>The event hub and consumer group that <see cref="IEventHubsReadingClient"/> reads.</summary>
public class EventHubsReadingOptions {
    /// <summary>A connection string of the namespace or the event hub. Leave it empty to sign in with an identity instead.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>The host name of the namespace, such as <c>contoso.servicebus.windows.net</c>, to sign in to with an identity.</summary>
    public string? FullyQualifiedNamespace { get; set; }

    /// <summary>The name of the event hub. Optional when the connection string names it.</summary>
    public string? EventHubName { get; set; }

    /// <summary>The consumer group to read as. The default is <c>$Default</c>.</summary>
    public string ConsumerGroup { get; set; } = "$Default";

    /// <summary>Checks that exactly one way to connect is set, with an event hub and a consumer group.</summary>
    /// <exception cref="ArgumentException">A setting is missing or not valid.</exception>
    public void Validate() {
        EventHubsConnectionValidator.Validate(ConnectionString, FullyQualifiedNamespace, EventHubName);
        Guard.NotBlank(ConsumerGroup, nameof(ConsumerGroup));
    }
}
