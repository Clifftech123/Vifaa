# Manage queues

This article shows how to create, read, update and delete queues, and read their runtime properties such as the message count.

## Prerequisites

- The `Vifaa.ServiceBus` package, with `IServiceBusManagementClient` registered as shown in the [Azure Service Bus overview](index.md). In the examples, `management` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusManagementClient
using Vifaa.ServiceBus.Models;
```

## Set up the management client

`IServiceBusManagementClient` creates and changes queues, topics, subscriptions and rules. In the examples, `management` is that interface. It uses the Azure SDK `Azure.Messaging.ServiceBus.Administration` types for every setting.

```csharp
using Azure.Messaging.ServiceBus.Administration; // CreateQueueOptions, QueueProperties and the rest

builder.Services.AddVifaa()
    .AddServiceBusManagement(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net");
```

It needs the **Azure Service Bus Data Owner** role, or a connection string with the `Manage` right.

## Create a queue

`CreateQueueAsync` creates a queue. Throws if it exists.

```csharp
QueueProperties queue = await management.CreateQueueAsync(new CreateQueueOptions("orders") {
    MaxDeliveryCount = 5,
    LockDuration = TimeSpan.FromMinutes(1),
    DeadLetteringOnMessageExpiration = true
});
```

## Create a queue if it does not exist

`CreateQueueIfNotExistsAsync` creates a queue, or returns `false` if it exists.

```csharp
bool created = await management.CreateQueueIfNotExistsAsync(new CreateQueueOptions("orders") { RequiresSession = true });
```

## Check that a queue exists

`QueueExistsAsync` checks whether a queue exists.

```csharp
bool exists = await management.QueueExistsAsync("orders");
```

## Get a queue

`GetQueueAsync` reads the settings of a queue.

```csharp
QueueProperties queue = await management.GetQueueAsync("orders");
```

## List queues

`GetQueuesAsync` lists every queue of the namespace.

```csharp
await foreach (QueueProperties queue in management.GetQueuesAsync())
    Console.WriteLine(queue.Name);
```

## Update a queue

`UpdateQueueAsync` changes a queue: read it, change the properties, then send it back. Some settings, such as sessions, cannot change.

```csharp
var queue = await management.GetQueueAsync("orders");
queue.MaxDeliveryCount = 10;
await management.UpdateQueueAsync(queue);
```

## Get queue runtime properties

`GetQueueRuntimePropertiesAsync` reads the message counts and size of a queue.

```csharp
QueueRuntimeProperties runtime = await management.GetQueueRuntimePropertiesAsync("orders");
Console.WriteLine($"{runtime.ActiveMessageCount} active, {runtime.DeadLetterMessageCount} dead-lettered");
```

## List queue runtime properties

`GetQueuesRuntimePropertiesAsync` reads the counts of every queue.

```csharp
await foreach (QueueRuntimeProperties runtime in management.GetQueuesRuntimePropertiesAsync())
    Console.WriteLine($"{runtime.Name}: {runtime.ActiveMessageCount}");
```

## Delete a queue

`DeleteQueueAsync` deletes a queue and its messages. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteQueueAsync("orders");
```

## Get namespace properties

`GetNamespacePropertiesAsync` reads the tier and messaging units of the namespace.

```csharp
NamespaceProperties ns = await management.GetNamespacePropertiesAsync();
Console.WriteLine($"{ns.Name} {ns.MessagingSku} {ns.MessagingUnits}");
```

## Next steps

- [Azure Service Bus overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IServiceBusManagementClient` in the API reference](xref:Vifaa.ServiceBus.IServiceBusManagementClient)
