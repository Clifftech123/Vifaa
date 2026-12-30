namespace Vifaa.NotificationHubs.Models;

/// <summary>
/// Values for the templates that devices registered. Notification Hubs puts them into each device's template,
/// so one message reaches every platform.
/// </summary>
/// <remarks>Only devices with a template registration or installation template receive it.</remarks>
public sealed class NotificationHubsTemplateMessage : NotificationHubsPushMessage {
    /// <summary>Creates the message from the values the templates refer to.</summary>
    /// <param name="properties">
    /// The names and values, such as <c>message</c> for a template with <c>$(message)</c>. The names are not case
    /// sensitive. They are copied.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="properties"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">
    /// There are no properties, a name is blank or repeated, or a value is <c>null</c>.
    /// </exception>
    public NotificationHubsTemplateMessage(IReadOnlyDictionary<string, string> properties) {
        if (properties == null) throw new ArgumentNullException(nameof(properties));
        var copy = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var property in properties) {
            if (string.IsNullOrWhiteSpace(property.Key) || property.Value == null || copy.ContainsKey(property.Key))
                throw new ArgumentException("Every property needs a name that is used once, and a value.", nameof(properties));
            copy.Add(property.Key, property.Value);
        }

        if (copy.Count == 0) throw new ArgumentException("Set at least one property.", nameof(properties));
        Properties = new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(copy);
    }

    /// <summary>The names and values that are sent.</summary>
    public IReadOnlyDictionary<string, string> Properties { get; }
}
