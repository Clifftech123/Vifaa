namespace Vifaa.NotificationHubs.Models;

/// <summary>The push service a device is reached through.</summary>
public enum NotificationHubsPlatform {
    /// <summary>Apple Push Notification service, for iOS, iPadOS and macOS.</summary>
    Apns = 0,

    /// <summary>Firebase Cloud Messaging v1, for Android.</summary>
    FcmV1 = 1,

    /// <summary>Windows Push Notification Services.</summary>
    Wns = 2,

    /// <summary>Baidu Cloud Push, for Android in China.</summary>
    Baidu = 3,

    /// <summary>A platform Vifaa does not send to, such as the retired legacy FCM API. Read only.</summary>
    Other = 99
}
