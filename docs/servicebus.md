# Vifaa Service Bus guide

One section per method of `IServiceBusMessagingClient` and `IServiceBusManagementClient`. In the examples, `messaging` and `management` are those interfaces.

## Permissions and costs

With managed identity, give the application the **Azure Service Bus Data Sender** role to send and **Azure Service Bus Data Receiver** to receive and settle. Grant them on the queue or topic rather than the whole namespace when you can.

Service Bus is billed for operations on the Basic and Standard tiers, and for messaging units on Premium. Topics and subscriptions need Standard or Premium. See [Service Bus pricing](https://azure.microsoft.com/pricing/details/service-bus/).

## Setup

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusMessagingClient
using Vifaa.ServiceBus.Models; // ServiceBusOutgoingMessage, ServiceBusDelivery

builder.Services.AddVifaa()
    .AddServiceBusMessaging(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net");
```

Failed requests throw `AzureServiceException`. Its `ErrorCode` is the reason, such as `MessagingEntityNotFound` or `MessageLockLost`. The queue, topic and subscription must already exist; create them with `IServiceBusManagementClient` or in a deployment.

[SendMessageAsync](#sendmessageasync), [SendMessagesAsync](#sendmessagesasync), [ReceiveMessagesAsync](#receivemessagesasync), [ReceiveSubscriptionMessagesAsync](#receivesubscriptionmessagesasync), [CompleteMessageAsync](#completemessageasync), [AbandonMessageAsync](#abandonmessageasync), [DeadLetterMessageAsync](#deadlettermessageasync), [RenewMessageLockAsync](#renewmessagelockasync)

**Scheduling:** [ScheduleMessageAsync](#schedulemessageasync), [ScheduleMessagesAsync](#schedulemessagesasync), [CancelScheduledMessageAsync](#cancelscheduledmessageasync), [CancelScheduledMessagesAsync](#cancelscheduledmessagesasync)

**Peeking, deferring and dead letters:** [PeekMessagesAsync](#peekmessagesasync), [PeekSubscriptionMessagesAsync](#peeksubscriptionmessagesasync), [DeferMessageAsync](#defermessageasync), [ReceiveDeferredMessagesAsync](#receivedeferredmessagesasync), [ReceiveDeferredSubscriptionMessagesAsync](#receivedeferredsubscriptionmessagesasync), [ReceiveDeadLetterMessagesAsync](#receivedeadlettermessagesasync), [ReceiveDeadLetterSubscriptionMessagesAsync](#receivedeadlettersubscriptionmessagesasync)

**Sessions:** [AcceptSessionAsync](#acceptsessionasync), [AcceptSubscriptionSessionAsync](#acceptsubscriptionsessionasync)

**Processing continuously:** [ProcessMessagesAsync](#processmessagesasync), [ProcessSubscriptionMessagesAsync](#processsubscriptionmessagesasync), [ProcessSessionMessagesAsync](#processsessionmessagesasync), [ProcessSubscriptionSessionMessagesAsync](#processsubscriptionsessionmessagesasync)

**Management: queues:** [CreateQueueAsync](#createqueueasync), [CreateQueueIfNotExistsAsync](#createqueueifnotexistsasync), [GetQueueAsync](#getqueueasync), [GetQueuesAsync](#getqueuesasync), [UpdateQueueAsync](#updatequeueasync), [DeleteQueueAsync](#deletequeueasync), [QueueExistsAsync](#queueexistsasync), [GetQueueRuntimePropertiesAsync](#getqueueruntimepropertiesasync), [GetQueuesRuntimePropertiesAsync](#getqueuesruntimepropertiesasync)

**Management: topics:** [CreateTopicAsync](#createtopicasync), [CreateTopicIfNotExistsAsync](#createtopicifnotexistsasync), [GetTopicAsync](#gettopicasync), [GetTopicsAsync](#gettopicsasync), [UpdateTopicAsync](#updatetopicasync), [DeleteTopicAsync](#deletetopicasync), [TopicExistsAsync](#topicexistsasync), [GetTopicRuntimePropertiesAsync](#gettopicruntimepropertiesasync), [GetTopicsRuntimePropertiesAsync](#gettopicsruntimepropertiesasync)

**Management: subscriptions and rules:** [CreateSubscriptionAsync](#createsubscriptionasync), [CreateSubscriptionIfNotExistsAsync](#createsubscriptionifnotexistsasync), [GetSubscriptionAsync](#getsubscriptionasync), [GetSubscriptionsAsync](#getsubscriptionsasync), [UpdateSubscriptionAsync](#updatesubscriptionasync), [DeleteSubscriptionAsync](#deletesubscriptionasync), [SubscriptionExistsAsync](#subscriptionexistsasync), [GetSubscriptionRuntimePropertiesAsync](#getsubscriptionruntimepropertiesasync), [GetSubscriptionsRuntimePropertiesAsync](#getsubscriptionsruntimepropertiesasync), [CreateRuleAsync](#createruleasync), [CreateRuleIfNotExistsAsync](#createruleifnotexistsasync), [GetRuleAsync](#getruleasync), [GetRulesAsync](#getrulesasync), [UpdateRuleAsync](#updateruleasync), [DeleteRuleAsync](#deleteruleasync), [RuleExistsAsync](#ruleexistsasync), [GetNamespacePropertiesAsync](#getnamespacepropertiesasync)

## SendMessageAsync

Sends one message to a queue or topic.

```csharp
await messaging.SendMessageAsync("orders", new ServiceBusOutgoingMessage("order-42") { Subject = "created" });
```

## SendMessagesAsync

Sends several in one request, all or nothing.

```csharp
await messaging.SendMessagesAsync("orders", new[] { new ServiceBusOutgoingMessage("order-43"), new ServiceBusOutgoingMessage("order-44") });
```

## ReceiveMessagesAsync

Receives from a queue. Each message is locked until you settle it.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders", maxMessages: 10, maxWaitTime: TimeSpan.FromSeconds(5)))
{
    Console.WriteLine(delivery.Body.ToString());
    await messaging.CompleteMessageAsync(delivery);
}
```

## ReceiveSubscriptionMessagesAsync

Receives from a subscription of a topic.

```csharp
foreach (var delivery in await messaging.ReceiveSubscriptionMessagesAsync("order-events", "billing"))
    await messaging.CompleteMessageAsync(delivery);
```

## CompleteMessageAsync

Removes a handled message.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
    await messaging.CompleteMessageAsync(delivery);
```

## AbandonMessageAsync

Releases a message so it is delivered again.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
    await messaging.AbandonMessageAsync(delivery);
```

## DeadLetterMessageAsync

Sets aside a message that cannot be handled.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
    await messaging.DeadLetterMessageAsync(delivery, "invalid", "The order has no customer.");
```

## RenewMessageLockAsync

Keeps the lock during long work.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
{
    await messaging.RenewMessageLockAsync(delivery);
    await messaging.CompleteMessageAsync(delivery);
}
```

## ScheduleMessageAsync

Sends a message that becomes visible at a later time, and returns its sequence number to cancel it.

```csharp
long sequenceNumber = await messaging.ScheduleMessageAsync("reminders",
    new ServiceBusOutgoingMessage("renew-subscription"), DateTimeOffset.UtcNow.AddDays(1));
```

## ScheduleMessagesAsync

Schedules several messages for the same time, in one request.

```csharp
IReadOnlyList<long> numbers = await messaging.ScheduleMessagesAsync("reminders",
    new[] { new ServiceBusOutgoingMessage("a"), new ServiceBusOutgoingMessage("b") }, DateTimeOffset.UtcNow.AddHours(1));
```

## CancelScheduledMessageAsync

Cancels a scheduled message that has not been enqueued yet.

```csharp
await messaging.CancelScheduledMessageAsync("reminders", sequenceNumber);
```

## CancelScheduledMessagesAsync

Cancels several scheduled messages.

```csharp
await messaging.CancelScheduledMessagesAsync("reminders", numbers);
```

## PeekMessagesAsync

Reads messages without locking or removing them, such as to look at a queue. Pass a sequence number to continue from it.

```csharp
IReadOnlyList<ServiceBusDelivery> peeked = await messaging.PeekMessagesAsync("orders", maxMessages: 10);
```

## PeekSubscriptionMessagesAsync

Peeks at the messages of a subscription.

```csharp
var peeked = await messaging.PeekSubscriptionMessagesAsync("events", "audit", maxMessages: 10);
```

## DeferMessageAsync

Sets a received message aside. It stays in the queue and is received again only by its sequence number.

```csharp
await messaging.DeferMessageAsync(delivery);
deferredNumbers.Add(delivery.SequenceNumber);
```

## ReceiveDeferredMessagesAsync

Receives deferred messages of a queue by their sequence numbers. Settle them as usual.

```csharp
foreach (ServiceBusDelivery deferred in await messaging.ReceiveDeferredMessagesAsync("orders", deferredNumbers))
    await messaging.CompleteMessageAsync(deferred);
```

## ReceiveDeferredSubscriptionMessagesAsync

Receives deferred messages of a subscription.

```csharp
var deferred = await messaging.ReceiveDeferredSubscriptionMessagesAsync("events", "audit", deferredNumbers);
```

## ReceiveDeadLetterMessagesAsync

Receives from the dead-letter queue of a queue, to inspect, resend or remove failed messages.

```csharp
foreach (ServiceBusDelivery dead in await messaging.ReceiveDeadLetterMessagesAsync("orders", maxMessages: 20)) {
    Console.WriteLine($"{dead.MessageId}: {dead.DeadLetterReason}");
    await messaging.CompleteMessageAsync(dead);
}
```

## ReceiveDeadLetterSubscriptionMessagesAsync

Receives from the dead-letter queue of a subscription.

```csharp
var dead = await messaging.ReceiveDeadLetterSubscriptionMessagesAsync("events", "audit", maxMessages: 20);
```

## AcceptSessionAsync

Locks a session of a session-enabled queue, so only this receiver gets its messages, in order. Without an id it takes the next free session. Dispose it to release the lock.

```csharp
await using ServiceBusSession session = await messaging.AcceptSessionAsync("checkout", sessionId: "cart-17");
foreach (ServiceBusDelivery step in await session.ReceiveMessagesAsync(maxMessages: 10))
    await messaging.CompleteMessageAsync(step);
await session.SetStateAsync(BinaryData.FromString("step-3"));
```

## AcceptSubscriptionSessionAsync

Locks a session of a session-enabled subscription.

```csharp
await using var session = await messaging.AcceptSubscriptionSessionAsync("events", "per-customer");
```

## ProcessMessagesAsync

Receives messages continuously and passes each to a handler until the token is cancelled. Locks are renewed while the handler runs. By default a message is completed when the handler returns, and abandoned when it throws.

```csharp
await messaging.ProcessMessagesAsync("orders",
    async (delivery, token) => await HandleOrderAsync(delivery.Body.ToString(), token),
    error => { logger.LogError(error.Exception, "Processing {Path} failed", error.EntityPath); return Task.CompletedTask; },
    new ServiceBusProcessingOptions { MaxConcurrentCalls = 4 },
    stoppingToken);
```

## ProcessSubscriptionMessagesAsync

Processes the messages of a subscription continuously.

```csharp
await messaging.ProcessSubscriptionMessagesAsync("events", "audit", HandleAsync, HandleErrorAsync, cancellationToken: stoppingToken);
```

## ProcessSessionMessagesAsync

Processes a session-enabled queue continuously: several sessions at once, each in order.

```csharp
await messaging.ProcessSessionMessagesAsync("checkout", HandleAsync, HandleErrorAsync,
    new ServiceBusProcessingOptions { MaxConcurrentSessions = 8, SessionIdleTimeout = TimeSpan.FromSeconds(30) }, stoppingToken);
```

## ProcessSubscriptionSessionMessagesAsync

Processes a session-enabled subscription continuously.

```csharp
await messaging.ProcessSubscriptionSessionMessagesAsync("events", "per-customer", HandleAsync, HandleErrorAsync, cancellationToken: stoppingToken);
```

## Management setup

`IServiceBusManagementClient` creates and changes queues, topics, subscriptions and rules. In the examples, `management` is that interface. It uses the Azure SDK `Azure.Messaging.ServiceBus.Administration` types for every setting.

```csharp
using Azure.Messaging.ServiceBus.Administration; // CreateQueueOptions, QueueProperties and the rest

builder.Services.AddVifaa()
    .AddServiceBusManagement(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net");
```

It needs the **Azure Service Bus Data Owner** role, or a connection string with the `Manage` right.

## CreateQueueAsync

Creates a queue. Throws if it exists.

```csharp
QueueProperties queue = await management.CreateQueueAsync(new CreateQueueOptions("orders") {
    MaxDeliveryCount = 5,
    LockDuration = TimeSpan.FromMinutes(1),
    DeadLetteringOnMessageExpiration = true
});
```

## CreateQueueIfNotExistsAsync

Creates a queue, or returns `false` if it exists.

```csharp
bool created = await management.CreateQueueIfNotExistsAsync(new CreateQueueOptions("orders") { RequiresSession = true });
```

## GetQueueAsync

Reads the settings of a queue.

```csharp
QueueProperties queue = await management.GetQueueAsync("orders");
```

## GetQueuesAsync

Lists every queue of the namespace.

```csharp
await foreach (QueueProperties queue in management.GetQueuesAsync())
    Console.WriteLine(queue.Name);
```

## UpdateQueueAsync

Changes a queue: read it, change the properties, then send it back. Some settings, such as sessions, cannot change.

```csharp
var queue = await management.GetQueueAsync("orders");
queue.MaxDeliveryCount = 10;
await management.UpdateQueueAsync(queue);
```

## DeleteQueueAsync

Deletes a queue and its messages. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteQueueAsync("orders");
```

## QueueExistsAsync

Checks whether a queue exists.

```csharp
bool exists = await management.QueueExistsAsync("orders");
```

## GetQueueRuntimePropertiesAsync

Reads the message counts and size of a queue.

```csharp
QueueRuntimeProperties runtime = await management.GetQueueRuntimePropertiesAsync("orders");
Console.WriteLine($"{runtime.ActiveMessageCount} active, {runtime.DeadLetterMessageCount} dead-lettered");
```

## GetQueuesRuntimePropertiesAsync

Reads the counts of every queue.

```csharp
await foreach (QueueRuntimeProperties runtime in management.GetQueuesRuntimePropertiesAsync())
    Console.WriteLine($"{runtime.Name}: {runtime.ActiveMessageCount}");
```

## CreateTopicAsync

Creates a topic. Throws if it exists.

```csharp
TopicProperties topic = await management.CreateTopicAsync(new CreateTopicOptions("events") { DefaultMessageTimeToLive = TimeSpan.FromDays(7) });
```

## CreateTopicIfNotExistsAsync

Creates a topic, or returns `false` if it exists.

```csharp
bool created = await management.CreateTopicIfNotExistsAsync(new CreateTopicOptions("events"));
```

## GetTopicAsync

Reads the settings of a topic.

```csharp
TopicProperties topic = await management.GetTopicAsync("events");
```

## GetTopicsAsync

Lists every topic.

```csharp
await foreach (TopicProperties topic in management.GetTopicsAsync())
    Console.WriteLine(topic.Name);
```

## UpdateTopicAsync

Changes a topic.

```csharp
var topic = await management.GetTopicAsync("events");
topic.DefaultMessageTimeToLive = TimeSpan.FromDays(14);
await management.UpdateTopicAsync(topic);
```

## DeleteTopicAsync

Deletes a topic with its subscriptions. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteTopicAsync("events");
```

## TopicExistsAsync

Checks whether a topic exists.

```csharp
bool exists = await management.TopicExistsAsync("events");
```

## GetTopicRuntimePropertiesAsync

Reads the size and subscription count of a topic.

```csharp
TopicRuntimeProperties runtime = await management.GetTopicRuntimePropertiesAsync("events");
```

## GetTopicsRuntimePropertiesAsync

Reads the runtime properties of every topic.

```csharp
await foreach (TopicRuntimeProperties runtime in management.GetTopicsRuntimePropertiesAsync())
    Console.WriteLine($"{runtime.Name}: {runtime.SubscriptionCount} subscriptions");
```

## CreateSubscriptionAsync

Creates a subscription. Throws if it exists.

```csharp
SubscriptionProperties subscription = await management.CreateSubscriptionAsync(
    new CreateSubscriptionOptions("events", "audit") { MaxDeliveryCount = 5 });
```

## CreateSubscriptionIfNotExistsAsync

Creates a subscription, or returns `false` if it exists.

```csharp
bool created = await management.CreateSubscriptionIfNotExistsAsync(new CreateSubscriptionOptions("events", "audit"));
```

## GetSubscriptionAsync

Reads the settings of a subscription.

```csharp
SubscriptionProperties subscription = await management.GetSubscriptionAsync("events", "audit");
```

## GetSubscriptionsAsync

Lists the subscriptions of a topic.

```csharp
await foreach (SubscriptionProperties subscription in management.GetSubscriptionsAsync("events"))
    Console.WriteLine(subscription.SubscriptionName);
```

## UpdateSubscriptionAsync

Changes a subscription.

```csharp
var subscription = await management.GetSubscriptionAsync("events", "audit");
subscription.LockDuration = TimeSpan.FromMinutes(2);
await management.UpdateSubscriptionAsync(subscription);
```

## DeleteSubscriptionAsync

Deletes a subscription. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteSubscriptionAsync("events", "audit");
```

## SubscriptionExistsAsync

Checks whether a subscription exists.

```csharp
bool exists = await management.SubscriptionExistsAsync("events", "audit");
```

## GetSubscriptionRuntimePropertiesAsync

Reads the message counts of a subscription.

```csharp
SubscriptionRuntimeProperties runtime = await management.GetSubscriptionRuntimePropertiesAsync("events", "audit");
```

## GetSubscriptionsRuntimePropertiesAsync

Reads the message counts of every subscription of a topic.

```csharp
await foreach (SubscriptionRuntimeProperties runtime in management.GetSubscriptionsRuntimePropertiesAsync("events"))
    Console.WriteLine($"{runtime.SubscriptionName}: {runtime.ActiveMessageCount}");
```

## CreateRuleAsync

Adds a filter rule to a subscription, so it receives only matching messages. Throws if it exists.

```csharp
RuleProperties rule = await management.CreateRuleAsync("events", "audit",
    new CreateRuleOptions("high-value", new SqlRuleFilter("amount > 1000")));
```

## CreateRuleIfNotExistsAsync

Adds a rule, or returns `false` if it exists.

```csharp
bool created = await management.CreateRuleIfNotExistsAsync("events", "audit",
    new CreateRuleOptions("orders-only", new CorrelationRuleFilter { Subject = "order" }));
```

## GetRuleAsync

Reads a rule.

```csharp
RuleProperties rule = await management.GetRuleAsync("events", "audit", "high-value");
```

## GetRulesAsync

Lists the rules of a subscription. A new subscription has a `$Default` rule that matches everything.

```csharp
await foreach (RuleProperties rule in management.GetRulesAsync("events", "audit"))
    Console.WriteLine($"{rule.Name}: {rule.Filter}");
```

## UpdateRuleAsync

Changes a rule.

```csharp
var rule = await management.GetRuleAsync("events", "audit", "high-value");
rule.Filter = new SqlRuleFilter("amount > 5000");
await management.UpdateRuleAsync("events", "audit", rule);
```

## DeleteRuleAsync

Deletes a rule. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteRuleAsync("events", "audit", "$Default");
```

## RuleExistsAsync

Checks whether a rule exists.

```csharp
bool exists = await management.RuleExistsAsync("events", "audit", "high-value");
```

## GetNamespacePropertiesAsync

Reads the tier and messaging units of the namespace.

```csharp
NamespaceProperties ns = await management.GetNamespacePropertiesAsync();
Console.WriteLine($"{ns.Name} {ns.MessagingSku} {ns.MessagingUnits}");
```

## Not covered

| Feature | Why |
| --- | --- |
| Creating namespaces, authorization rules and network rules | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.ServiceBus`. |
| Transactions across several sends and settlements | They need one shared `ServiceBusClient` and a `TransactionScope`; wrap your own client with `FromClient`. |
| Processor events such as `SessionInitializingAsync` | `ProcessSessionMessagesAsync` covers the common case; use `ServiceBusSessionProcessor` for the rest. |
