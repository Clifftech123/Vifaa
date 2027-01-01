# Event Grid permissions, costs and limits

What Azure Event Grid needs from Azure, what it costs, and what `Vifaa.EventGrid` leaves to other tools.

## Permissions and costs

Without an access key, give the identity of the application the **EventGrid Data Sender** role on the topic or domain. A custom role needs only the data action `Microsoft.EventGrid/events/send/action`. See [authentication with Microsoft Entra ID](https://learn.microsoft.com/azure/event-grid/authenticate-with-microsoft-entra-id).

With an **access key**, no role is needed. The key can publish anything to the topic or domain, so keep it in a secret store. Keys stop working when local authentication is turned off on the resource.

Event Grid is billed per operation. Each event you publish is one operation, and so is each attempt to deliver it to a subscriber. Events are counted in blocks of 64 KB, so an event of 130 KB counts as three. A batch saves requests, not operations. See [Event Grid pricing](https://azure.microsoft.com/pricing/details/event-grid/).

## Set up a topic or domain

Create the topic or domain with the CloudEvents 1.0 input schema, the one Microsoft recommends. For a topic:

```sh
az eventgrid topic create --name contoso --resource-group shop --location westeurope --input-schema cloudeventschemav1_0
```

Copy `Endpoint` from the overview page of the topic or domain, with its path. The application signs in with `DefaultAzureCredential`, or with the identity you set up through [Vifaa.Identity](../identity.md); set `AccessKey` to use a key instead. Wrong settings throw at startup. One registration works with one topic or domain.

To configure the Azure SDK client yourself, for example with a shared access signature, register an `EventGridPublisherClient`, pass a `factory` to `AddEventGridPublishing`, or call `EventGridPublishingClient.FromClient(...)`. Vifaa's retry settings then do not apply to it.

A topic or domain created with the older Event Grid schema works too: set `Schema = EventGridEventSchema.EventGrid`. That schema carries JSON content only, no extension attributes, and needs a subject; when you leave it out, the source is used. `DataVersion` defaults to `1.0`.

## Good to know

- **Errors.** Failed requests, including network and sign-in failures, throw `AzureServiceException`. `StatusCode` is 0 when the service was not reached and `null` when signing in failed. Cancelling your token gives an `OperationCanceledException`.
- **Success.** The call completes when Event Grid has accepted the events, not when a subscriber has received them.
- **Retries.** Turn them off with `VifaaRetryOptions.None` when you want to handle every failure yourself.
- **Content.** Every subscriber of the topic can read the event, so do not put secrets in it.

## Not covered

| Feature | Why |
| --- | --- |
| Creating topics, domains, namespaces and subscriptions | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.EventGrid`. |
| Push delivery to webhooks and validation handshakes | Handled by the receiving endpoint, not by a client library. |
| The MQTT broker of namespaces | Clients connect with an MQTT library, not this API. |
