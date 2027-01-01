namespace Vifaa.NotificationHubs.Models;

/// <summary>A template of an installation: the native payload, with <c>$(name)</c> placeholders that template messages fill.</summary>
public sealed class NotificationHubsInstallationTemplate {
    /// <summary>The native payload with placeholders, such as <c>{"aps":{"alert":"$(message)"}}</c>.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>Optional. Native headers, such as <c>apns-priority</c> or <c>X-WNS-Type</c>.</summary>
    public IDictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
}
