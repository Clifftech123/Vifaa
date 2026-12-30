# Vifaa.Queues

A small, injectable client for Azure Queue Storage. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.Queues
```

## Register

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddQueueStorage();
```

## Use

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

## What you can do

- Send text or bytes, one message or several, with a delay and a time to live
- Receive messages, or peek without hiding them
- Update a message and extend its visibility timeout
- Create, list, clear and delete queues

See the [Queues guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/queues.md) for every method with an example.

## Errors

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure. That includes a failed sign-in, with the error code `AuthenticationFailed`.

## Connecting

Pass any configured Azure SDK client, including one that uses managed identity. A connection string, an account key or a SAS token also work through `StorageOptions`. Keep them out of source control.

## Related packages

[Vifaa.Blobs](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Blobs) · [Vifaa.Tables](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Tables) · [Vifaa.Files](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Files)

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
