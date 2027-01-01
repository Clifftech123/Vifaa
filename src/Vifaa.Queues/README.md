# Azure Queue Storage for .NET with Vifaa

`Vifaa.Queues` gives your application one injectable client, `IQueueStorageClient`, for Azure Queue Storage. It sends, receives, peeks at, updates and deletes messages, and manages queues, their settings and access links. You don't need to install `Azure.Storage.Queues` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/queues/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.Queues.IQueueStorageClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Queues) | [Package](https://www.nuget.org/packages/Vifaa.Queues)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.Queues
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure storage account](https://learn.microsoft.com/azure/storage/common/storage-account-create), or the [Azurite emulator](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) on your computer.

### Register the client

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddQueueStorage();
```

In Azure, sign in with a managed identity instead, so there are no keys to store. Install `Vifaa.Identity`, set `options.Storage.AccountName`, and call `AddManagedIdentity()`. See [Authentication](https://clifftech123.github.io/Vifaa/docs/identity.html). A connection string, an account key or a SAS token also work through `StorageOptions`; keep them out of source control. If your application already registers a `QueueServiceClient`, call `AddQueueStorage()` with no settings and Vifaa uses it.

## Key concepts

- **Queues and messages.** A queue holds messages of up to 64 KB, in text or bytes, for up to seven days by default.
- **Visibility timeout.** A received message is hidden for the timeout you choose. Delete it when its work is done; otherwise it becomes visible and is delivered again.
- **Pop receipt.** Receiving a message returns a pop receipt. Updating or deleting the message needs the latest one.
- **At least once.** A message can be delivered more than once, so make its handling safe to repeat.

## Examples

```csharp
using Vifaa.Queues;

public sealed class OrderWorker(IQueueStorageClient queues)
{
    public async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        var messages = await queues.ReceiveMessagesAsync(
            "orders", maxMessages: 10, visibilityTimeout: TimeSpan.FromMinutes(1), cancellationToken);

        foreach (var message in messages)
        {
            await HandleAsync(message.MessageText, cancellationToken);
            await queues.DeleteMessageAsync("orders", message.MessageId, message.PopReceipt!, cancellationToken);
        }
    }

    private static Task HandleAsync(string order, CancellationToken cancellationToken) => Task.CompletedTask;
}
```

Delete a message only after handling it. If the visibility timeout ends first, the message is delivered again.

## Troubleshooting

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure. That includes a failed sign-in, with the error code `AuthenticationFailed`.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Manage queues](https://clifftech123.github.io/Vifaa/docs/queues/manage-queues.html)
- [Send and receive messages](https://clifftech123.github.io/Vifaa/docs/queues/send-receive.html)
- [Manage queue and service settings](https://clifftech123.github.io/Vifaa/docs/queues/settings.html)
- [Create access links (SAS)](https://clifftech123.github.io/Vifaa/docs/queues/access-links.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/queues/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
