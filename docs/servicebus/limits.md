# Service Bus permissions, costs and limits

What Azure Service Bus needs from Azure, what it costs, and what `Vifaa.ServiceBus` leaves to other tools.

## Permissions and costs

With managed identity, give the application the **Azure Service Bus Data Sender** role to send and **Azure Service Bus Data Receiver** to receive and settle. Grant them on the queue or topic rather than the whole namespace when you can.

Service Bus is billed for operations on the Basic and Standard tiers, and for messaging units on Premium. Topics and subscriptions need Standard or Premium. See [Service Bus pricing](https://azure.microsoft.com/pricing/details/service-bus/).

## Before you start

The queue, topic and subscription must already exist. Create them with `IServiceBusManagementClient` or in a deployment.

## Not covered

| Feature | Why |
| --- | --- |
| Creating namespaces, authorization rules and network rules | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.ServiceBus`. |
| Transactions across several sends and settlements | They need one shared `ServiceBusClient` and a `TransactionScope`; wrap your own client with `FromClient`. |
| Processor events such as `SessionInitializingAsync` | `ProcessSessionMessagesAsync` covers the common case; use `ServiceBusSessionProcessor` for the rest. |
