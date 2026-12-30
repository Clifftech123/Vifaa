namespace Vifaa.EventHubs.Internal;

/// <summary>Checks the settings that say which event hub to connect to, and how.</summary>
internal static class EventHubsConnectionValidator {
    internal static void Validate(string? connectionString, string? fullyQualifiedNamespace, string? eventHubName) {
        if (string.IsNullOrWhiteSpace(connectionString) == string.IsNullOrWhiteSpace(fullyQualifiedNamespace))
            throw new ArgumentException("Set either ConnectionString or FullyQualifiedNamespace.");

        if (string.IsNullOrWhiteSpace(connectionString)) {
            if (string.IsNullOrWhiteSpace(eventHubName)) throw new ArgumentException("Set EventHubName.");
            if (Uri.CheckHostName(fullyQualifiedNamespace) == UriHostNameType.Unknown)
                throw new ArgumentException("Set FullyQualifiedNamespace to a host name, such as 'contoso.servicebus.windows.net'.");
            return;
        }

        EventHubsConnectionStringProperties properties;
        try {
            properties = EventHubsConnectionStringProperties.Parse(connectionString);
        }
        // The inner error is left out, so that nothing from the connection string reaches a log.
        catch (Exception error) when (error is ArgumentException || error is FormatException) {
            throw new ArgumentException("ConnectionString is not a valid Event Hubs connection string.");
        }

        var hasKey = !string.IsNullOrWhiteSpace(properties.SharedAccessKeyName) && !string.IsNullOrWhiteSpace(properties.SharedAccessKey);
        if (properties.Endpoint == null || hasKey != string.IsNullOrWhiteSpace(properties.SharedAccessSignature))
            throw new ArgumentException("ConnectionString needs an Endpoint, and either a shared access key with its name or a shared access signature.");

        var hasOwnName = !string.IsNullOrWhiteSpace(properties.EventHubName);
        if (!hasOwnName && string.IsNullOrWhiteSpace(eventHubName))
            throw new ArgumentException("Set EventHubName. ConnectionString does not name an event hub.");
        if (hasOwnName && !string.IsNullOrWhiteSpace(eventHubName) &&
            !string.Equals(properties.EventHubName, eventHubName, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("EventHubName and ConnectionString name different event hubs.");
    }
}
