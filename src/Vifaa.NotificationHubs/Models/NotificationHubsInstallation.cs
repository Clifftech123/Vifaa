namespace Vifaa.NotificationHubs.Models;

/// <summary>One app on one device, as the hub knows it: how to reach it and the tags that target it.</summary>
public sealed class NotificationHubsInstallation {
    /// <summary>The id the app chose for itself, such as a GUID kept on the device.</summary>
    public string InstallationId { get; set; } = string.Empty;

    /// <summary>The push service the device uses.</summary>
    public NotificationHubsPlatform Platform { get; set; }

    /// <summary>The device token or channel the push service gave the app.</summary>
    public string PushChannel { get; set; } = string.Empty;

    /// <summary>Optional. The user of the device, which <c>$UserId:{...}</c> targets.</summary>
    public string? UserId { get; set; }

    /// <summary>The tags, at most 60.</summary>
    public IList<string> Tags { get; set; } = new List<string>();

    /// <summary>The templates, by name.</summary>
    public IDictionary<string, NotificationHubsInstallationTemplate> Templates { get; set; } =
        new Dictionary<string, NotificationHubsInstallationTemplate>();

    /// <summary>Read only. Whether the push service reported the channel as no longer valid.</summary>
    public bool? PushChannelExpired { get; set; }

    /// <summary>Read only. When the hub removes the installation if it is not updated.</summary>
    public DateTimeOffset? ExpiresOn { get; set; }
}
