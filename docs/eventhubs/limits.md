# Event Hubs permissions, costs and limits

What Azure Event Hubs needs from Azure, what it costs, and what `Vifaa.EventHubs` leaves to other tools.

## Permissions and costs

With managed identity, give the application only the roles it uses:

| To | Role | Grant it on |
| --- | --- | --- |
| Send events | **Azure Event Hubs Data Sender** | The event hub |
| Read events | **Azure Event Hubs Data Receiver** | The event hub |
| Keep checkpoints | **Storage Blob Data Contributor** | The checkpoint container |

Reading always needs the last two together. A new role can take a few minutes to work.

Event Hubs is billed for the capacity you choose. Basic and Standard also bill the events sent, in steps of 64 KB: an event of 96 KB counts as two. Reading events is not billed per event. Every checkpoint is a write to Blob Storage, and consumers also write there to share the partitions. See [Event Hubs pricing](https://azure.microsoft.com/pricing/details/event-hubs/) and [Blob Storage pricing](https://azure.microsoft.com/pricing/details/storage/blobs/).

| Limit | Basic | Standard | Premium | Dedicated |
| --- | --- | --- | --- | --- |
| Largest request, for one event or a batch | 256 KB | 1 MB | 1 MB | 20 MB |
| Consumer groups for each event hub | 1 | 20 | 100 | 1,000 |
| Longest time events are kept | 1 day | 7 days | 90 days | 90 days |

See [quotas and limits](https://learn.microsoft.com/azure/event-hubs/event-hubs-quotas) for the rest.

## Set up the event hub and checkpoints

Each registration works with one event hub. For a second one, create the client yourself with `new EventHubsSendingClient(options)`. The consumer group is `$Default` unless you set `options.ConsumerGroup`.

The event hub, consumer group and blob container must already exist. The container is not created for you, because a mistyped name would then make every event be read again. Create it once:

```sh
az storage container create --account-name contoso --name billing-checkpoints --auth-mode login
```

Use one container for each consumer group, and nothing else in it. In that storage account, turn off hierarchical namespace, blob soft delete and versioning, as [Microsoft recommends](https://learn.microsoft.com/azure/event-hubs/event-processor-balance-partition-load#checkpoint).

## Not covered

| Feature | Why |
| --- | --- |
| Creating namespaces, event hubs and consumer groups | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.EventHubs`. |
| Kafka clients | Event Hubs takes Kafka clients directly; use a Kafka library. |
| Schema Registry | A separate package, `Azure.Data.SchemaRegistry`. |
| Idempotent publishing | A preview option of the SDK's buffered producer. |
