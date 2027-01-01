namespace Vifaa.NotificationHubs.Internal;

/// <summary>Turns installations into the SDK's and back.</summary>
internal static class NotificationHubsInstallationMapper {
    internal static Installation ToInstallation(NotificationHubsInstallation installation) {
        var sdk = new Installation {
            InstallationId = installation.InstallationId,
            Platform = installation.Platform switch {
                NotificationHubsPlatform.Apns => NotificationPlatform.Apns,
                NotificationHubsPlatform.FcmV1 => NotificationPlatform.FcmV1,
                NotificationHubsPlatform.Wns => NotificationPlatform.Wns,
                NotificationHubsPlatform.Baidu => NotificationPlatform.Baidu,
                _ => throw new ArgumentException("Set Platform to Apns, FcmV1, Wns or Baidu.", nameof(installation))
            },
            PushChannel = installation.PushChannel,
            UserId = installation.UserId,
            Tags = installation.Tags.ToList()
        };
        if (installation.Templates.Count > 0)
            sdk.Templates = installation.Templates.ToDictionary(template => template.Key, template => ToInstallationTemplate(template.Value));
        return sdk;
    }

    internal static InstallationTemplate ToInstallationTemplate(NotificationHubsInstallationTemplate template) => new() {
        Body = template.Body,
        Headers = new Dictionary<string, string>(template.Headers)
    };

    internal static NotificationHubsInstallation ToNotificationHubsInstallation(Installation installation) => new() {
        InstallationId = installation.InstallationId,
        Platform = installation.Platform switch {
            NotificationPlatform.Apns => NotificationHubsPlatform.Apns,
            NotificationPlatform.FcmV1 => NotificationHubsPlatform.FcmV1,
            NotificationPlatform.Wns => NotificationHubsPlatform.Wns,
            NotificationPlatform.Baidu => NotificationHubsPlatform.Baidu,
            _ => NotificationHubsPlatform.Other
        },
        PushChannel = installation.PushChannel ?? string.Empty,
        UserId = installation.UserId,
        Tags = installation.Tags?.ToList() ?? new List<string>(),
        Templates = installation.Templates?.ToDictionary(template => template.Key, template => new NotificationHubsInstallationTemplate {
            Body = template.Value.Body ?? string.Empty,
            Headers = template.Value.Headers == null ? new Dictionary<string, string>() : new Dictionary<string, string>(template.Value.Headers)
        }) ?? new Dictionary<string, NotificationHubsInstallationTemplate>(),
        PushChannelExpired = installation.PushChannelExpired,
        ExpiresOn = installation.ExpirationTime
    };
}
