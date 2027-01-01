# Notification Hubs permissions, costs and limits

What Azure Notification Hubs needs from Azure, what it costs, and what `Vifaa.NotificationHubs` leaves to other tools.

## Permissions and costs

The application signs in with the connection string of an **access policy of the hub**; a policy of the namespace cannot send. Create a policy with only the **Send** right for sending, and one with the **Manage** right for the installation client, which registers devices. `DefaultFullSharedAccessSignature` also works, but it can manage the hub too. Never put a connection string that can send into a client application.

The hub also needs the credentials of each platform: a Firebase service account for FCM v1, and a token or certificate for APNs.

Notification Hubs is billed per namespace, in Free, Basic and Standard tiers with different numbers of devices and pushes. Only Standard returns a notification identifier and has per-notification telemetry. See [Notification Hubs pricing](https://azure.microsoft.com/pricing/details/notification-hubs/).

## Your own SDK client

To configure the Azure SDK client yourself, for a proxy for example, give it to Vifaa. Its retry settings then apply.

```csharp
builder.Services.AddVifaa()
    .AddNotificationHubsPush(factory: _ => new Microsoft.Azure.NotificationHubs.NotificationHubClient(connectionString, "contoso-app"));
```

`StatusCode` is 0 when the hub could not be reached. When the hub rejects a request as malformed, the description it sent is left out, because it can quote the notification.

## Not covered

| Feature | Why |
| --- | --- |
| Creating namespaces and hubs, and setting platform credentials | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.NotificationHubs`. |
| The retired legacy FCM, MPNS and ADM platforms | Microsoft no longer delivers to them. |
| Browser (Web Push) notifications | Still in preview. |
