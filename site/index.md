---
_layout: landing
---

<div class="vf-hero">
<div class="vf-hero-text">
  <h1>The .NET toolkit for Azure</h1>
  <p>Stop writing the same Azure code in every project. Vifaa gives you one ready client for each service, with the methods you need already written, and sign-in, retries and errors handled for you. Start with <code>Vifaa.Core</code>, then add the services you use: Blob Storage, Cosmos DB, Service Bus, Key Vault and 10 more.</p>
  <div class="vf-actions">
    <a class="btn btn-primary" href="../docs/get-started.md">Get started</a>
    <a class="btn btn-outline-secondary" href="../docs/overview.md">What is Vifaa?</a>
  </div>
  <pre class="vf-install"><code>dotnet add package Vifaa.Core
dotnet add package Vifaa.Blobs</code></pre>
</div>
<div class="vf-hero-code">

```csharp
// Program.cs
builder.Services.AddVifaa(options =>
        options.Storage.ConnectionString = connectionString)
    .AddBlobStorage();

// Anywhere in your app
public sealed class ReportStore(IBlobStorageClient blobs)
{
    public Task SaveAsync(string name, byte[] report) =>
        blobs.UploadBlobAsync("reports", name, report);
}
```

</div>
</div>

## Why Vifaa

<div class="vf-grid vf-why">
  <div class="vf-card"><strong>Don't repeat yourself</strong><span>The everyday methods are already written, one client per service. The Azure SDK comes with the package, so there is nothing else to install.</span></div>
  <div class="vf-card"><strong>No keys to store</strong><span>Sign in with a managed identity in Azure and your own account on your computer.</span></div>
  <div class="vf-card"><strong>One way to handle errors</strong><span>Every failure is an <code>AzureServiceException</code> with the status and the reason. Retries are set once for every service.</span></div>
  <div class="vf-card"><strong>Runs where .NET runs</strong><span>.NET 8, 9, 10 and 11, and .NET Standard 2.1. Free and open source under the MIT license.</span></div>
</div>

## Start here

<div class="vf-grid">
  <a class="vf-card" href="../docs/get-started.md"><strong>Quickstart</strong><span>From an empty app to your first upload in five minutes.</span></a>
  <a class="vf-card" href="../docs/identity.md"><strong>Authentication</strong><span>Sign in with a managed identity, with no keys to store.</span></a>
  <a class="vf-card" href="../docs/configuration.md"><strong>Configuration and errors</strong><span>Settings, retries, your own SDK clients and error handling.</span></a>
  <a class="vf-card" href="api/index.md"><strong>API reference</strong><span>Every client, model and option.</span></a>
</div>

## Services

<div class="vf-grid">
  <a class="vf-card" href="../docs/blobs/index.md"><strong>Azure Blob Storage</strong><span>Containers, uploads, downloads, leases, versions and access links.</span></a>
  <a class="vf-card" href="../docs/cosmosdb/index.md"><strong>Azure Cosmos DB</strong><span>Items, queries, batches, the change feed, databases and containers.</span></a>
  <a class="vf-card" href="../docs/datalake/index.md"><strong>Azure Data Lake Storage</strong><span>File systems, directories, one-step renames and access control lists.</span></a>
  <a class="vf-card" href="../docs/eventgrid/index.md"><strong>Azure Event Grid</strong><span>Publish to topics and domains; send to and pull from namespace topics.</span></a>
  <a class="vf-card" href="../docs/eventhubs/index.md"><strong>Azure Event Hubs</strong><span>Send events, process them with checkpoints, or read them directly.</span></a>
  <a class="vf-card" href="../docs/files/index.md"><strong>Azure Files</strong><span>Shares, directories, files, snapshots, leases and handles.</span></a>
  <a class="vf-card" href="../docs/keyvault/index.md"><strong>Azure Key Vault</strong><span>Secrets, keys with cryptography, and certificates.</span></a>
  <a class="vf-card" href="../docs/managedredis/index.md"><strong>Azure Managed Redis</strong><span>Cached values, counters, hashes, lists, sets and locks.</span></a>
  <a class="vf-card" href="../docs/notificationhubs/index.md"><strong>Azure Notification Hubs</strong><span>Send and schedule push notifications; register devices.</span></a>
  <a class="vf-card" href="../docs/queues/index.md"><strong>Azure Queue Storage</strong><span>Send, receive, peek at and update messages.</span></a>
  <a class="vf-card" href="../docs/servicebus/index.md"><strong>Azure Service Bus</strong><span>Messages, sessions, scheduling and settlement; queues, topics and rules.</span></a>
  <a class="vf-card" href="../docs/signalr/index.md"><strong>Azure SignalR Service</strong><span>Send to users, groups and connections, and manage them.</span></a>
  <a class="vf-card" href="../docs/tables/index.md"><strong>Azure Table Storage</strong><span>Entities, queries, conditional updates and transactions.</span></a>
  <a class="vf-card" href="../docs/webpubsub/index.md"><strong>Azure Web PubSub</strong><span>Send to the hub, groups, users and connections; client access.</span></a>
</div>
