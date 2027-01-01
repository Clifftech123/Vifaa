# Manage topics and subscriptions

This article shows how to create, read, update and delete topics and their subscriptions, and read their runtime properties.

## Prerequisites

- The `Vifaa.ServiceBus` package, with `IServiceBusManagementClient` registered as shown in the [Azure Service Bus overview](index.md). In the examples, `management` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusManagementClient
using Vifaa.ServiceBus.Models;
```

## Create a topic

`CreateTopicAsync` creates a topic. Throws if it exists.

```csharp
TopicProperties topic = await management.CreateTopicAsync(new CreateTopicOptions("events") { DefaultMessageTimeToLive = TimeSpan.FromDays(7) });
```

## Create a topic if it does not exist

`CreateTopicIfNotExistsAsync` creates a topic, or returns `false` if it exists.

```csharp
bool created = await management.CreateTopicIfNotExistsAsync(new CreateTopicOptions("events"));
```

## Check that a topic exists

`TopicExistsAsync` checks whether a topic exists.

```csharp
bool exists = await management.TopicExistsAsync("events");
```

## Get a topic

`GetTopicAsync` reads the settings of a topic.

```csharp
TopicProperties topic = await management.GetTopicAsync("events");
```

## List topics

`GetTopicsAsync` lists every topic.

```csharp
await foreach (TopicProperties topic in management.GetTopicsAsync())
    Console.WriteLine(topic.Name);
```

## Update a topic

`UpdateTopicAsync` changes a topic.

```csharp
var topic = await management.GetTopicAsync("events");
topic.DefaultMessageTimeToLive = TimeSpan.FromDays(14);
await management.UpdateTopicAsync(topic);
```

## Get topic runtime properties

`GetTopicRuntimePropertiesAsync` reads the size and subscription count of a topic.

```csharp
TopicRuntimeProperties runtime = await management.GetTopicRuntimePropertiesAsync("events");
```

## List topic runtime properties

`GetTopicsRuntimePropertiesAsync` reads the runtime properties of every topic.

```csharp
await foreach (TopicRuntimeProperties runtime in management.GetTopicsRuntimePropertiesAsync())
    Console.WriteLine($"{runtime.Name}: {runtime.SubscriptionCount} subscriptions");
```

## Delete a topic

`DeleteTopicAsync` deletes a topic with its subscriptions. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteTopicAsync("events");
```

## Create a subscription

`CreateSubscriptionAsync` creates a subscription. Throws if it exists.

```csharp
SubscriptionProperties subscription = await management.CreateSubscriptionAsync(
    new CreateSubscriptionOptions("events", "audit") { MaxDeliveryCount = 5 });
```

## Create a subscription if it does not exist

`CreateSubscriptionIfNotExistsAsync` creates a subscription, or returns `false` if it exists.

```csharp
bool created = await management.CreateSubscriptionIfNotExistsAsync(new CreateSubscriptionOptions("events", "audit"));
```

## Check that a subscription exists

`SubscriptionExistsAsync` checks whether a subscription exists.

```csharp
bool exists = await management.SubscriptionExistsAsync("events", "audit");
```

## Get a subscription

`GetSubscriptionAsync` reads the settings of a subscription.

```csharp
SubscriptionProperties subscription = await management.GetSubscriptionAsync("events", "audit");
```

## List subscriptions

`GetSubscriptionsAsync` lists the subscriptions of a topic.

```csharp
await foreach (SubscriptionProperties subscription in management.GetSubscriptionsAsync("events"))
    Console.WriteLine(subscription.SubscriptionName);
```

## Update a subscription

`UpdateSubscriptionAsync` changes a subscription.

```csharp
var subscription = await management.GetSubscriptionAsync("events", "audit");
subscription.LockDuration = TimeSpan.FromMinutes(2);
await management.UpdateSubscriptionAsync(subscription);
```

## Get subscription runtime properties

`GetSubscriptionRuntimePropertiesAsync` reads the message counts of a subscription.

```csharp
SubscriptionRuntimeProperties runtime = await management.GetSubscriptionRuntimePropertiesAsync("events", "audit");
```

## List subscription runtime properties

`GetSubscriptionsRuntimePropertiesAsync` reads the message counts of every subscription of a topic.

```csharp
await foreach (SubscriptionRuntimeProperties runtime in management.GetSubscriptionsRuntimePropertiesAsync("events"))
    Console.WriteLine($"{runtime.SubscriptionName}: {runtime.ActiveMessageCount}");
```

## Delete a subscription

`DeleteSubscriptionAsync` deletes a subscription. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteSubscriptionAsync("events", "audit");
```

## Next steps

- [Azure Service Bus overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IServiceBusManagementClient` in the API reference](xref:Vifaa.ServiceBus.IServiceBusManagementClient)
