namespace Vifaa.NotificationHubs;

/// <summary>The hub that <see cref="INotificationHubsInstallationClient"/> manages devices of.</summary>
public class NotificationHubsInstallationOptions {
    /// <summary>
    /// The connection string of an access policy of the hub that has the <c>Manage</c> right:
    /// <c>Endpoint=sb://...;SharedAccessKeyName=...;SharedAccessKey=...</c>.
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>The name of the hub.</summary>
    public string? HubName { get; set; }

    /// <summary>The <see cref="Validate"/> operation checks the connection string and the hub name.</summary>
    /// <exception cref="ArgumentException">A value is missing or not valid.</exception>
    public void Validate() => NotificationHubsConnectionValidator.Validate(ConnectionString, HubName);
}
