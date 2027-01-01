# Manage subscription rules

A rule decides which messages of a topic reach a subscription, with a SQL or correlation filter and an optional action. This article shows how to manage rules.

## Prerequisites

- The `Vifaa.ServiceBus` package, with `IServiceBusManagementClient` registered as shown in the [Azure Service Bus overview](index.md). In the examples, `management` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusManagementClient
using Vifaa.ServiceBus.Models;
```

## Create a rule

`CreateRuleAsync` adds a filter rule to a subscription, so it receives only matching messages. Throws if it exists.

```csharp
RuleProperties rule = await management.CreateRuleAsync("events", "audit",
    new CreateRuleOptions("high-value", new SqlRuleFilter("amount > 1000")));
```

## Create a rule if it does not exist

`CreateRuleIfNotExistsAsync` adds a rule, or returns `false` if it exists.

```csharp
bool created = await management.CreateRuleIfNotExistsAsync("events", "audit",
    new CreateRuleOptions("orders-only", new CorrelationRuleFilter { Subject = "order" }));
```

## Check that a rule exists

`RuleExistsAsync` checks whether a rule exists.

```csharp
bool exists = await management.RuleExistsAsync("events", "audit", "high-value");
```

## Get a rule

`GetRuleAsync` reads a rule.

```csharp
RuleProperties rule = await management.GetRuleAsync("events", "audit", "high-value");
```

## List rules

`GetRulesAsync` lists the rules of a subscription. A new subscription has a `$Default` rule that matches everything.

```csharp
await foreach (RuleProperties rule in management.GetRulesAsync("events", "audit"))
    Console.WriteLine($"{rule.Name}: {rule.Filter}");
```

## Update a rule

`UpdateRuleAsync` changes a rule.

```csharp
var rule = await management.GetRuleAsync("events", "audit", "high-value");
rule.Filter = new SqlRuleFilter("amount > 5000");
await management.UpdateRuleAsync("events", "audit", rule);
```

## Delete a rule

`DeleteRuleAsync` deletes a rule. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteRuleAsync("events", "audit", "$Default");
```

## Next steps

- [Azure Service Bus overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IServiceBusManagementClient` in the API reference](xref:Vifaa.ServiceBus.IServiceBusManagementClient)
