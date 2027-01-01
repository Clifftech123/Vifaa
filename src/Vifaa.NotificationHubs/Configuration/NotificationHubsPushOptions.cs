namespace Vifaa.NotificationHubs;

/// <summary>How to reach a notification hub. Set both values.</summary>
/// <remarks>A connection string is a secret. Keep it out of source control.</remarks>
public class NotificationHubsPushOptions {
    /// <summary>
    /// The connection string of an access policy of the hub that has the <c>Send</c> right:
    /// <c>Endpoint=sb://...;SharedAccessKeyName=...;SharedAccessKey=...</c>.
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>The name of the hub.</summary>
    public string? HubName { get; set; }

    /// <summary>The <see cref="Validate"/> operation checks the connection string and the hub name.</summary>
    /// <exception cref="ArgumentException">A value is missing or not valid.</exception>
    public void Validate() => NotificationHubsConnectionValidator.Validate(ConnectionString, HubName);
}
