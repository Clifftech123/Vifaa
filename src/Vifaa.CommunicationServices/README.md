# Vifaa.CommunicationServices

Send email and SMS with Azure Communication Services and track delivery. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

> **Retirement:** Microsoft retires Azure Communication Services Email and SMS on 30 September 2028, and has limited new sign-ups since 23 October 2026. See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/communicationservices.md#retirement-read-this-first).

## Install

```sh
dotnet add package Vifaa.CommunicationServices
```

## Register

```csharp
using Vifaa;
using Vifaa.CommunicationServices;        // ICommunicationEmailClient, ICommunicationSmsClient
using Vifaa.CommunicationServices.Models; // CommunicationEmailMessage

var endpoint = new Uri("https://contoso.communication.azure.com");
builder.Services.AddVifaa()
    .AddCommunicationEmail(options => options.Endpoint = endpoint)
    .AddCommunicationSms(options => options.Endpoint = endpoint);
```

## Use

```csharp
using Vifaa.CommunicationServices;
using Vifaa.CommunicationServices.Models;

public sealed class ShippingNotice(ICommunicationEmailClient email)
{
    public async Task<Guid> SendAsync(string address, Guid operationId, CancellationToken cancellationToken)
    {
        var message = new CommunicationEmailMessage("donotreply@contoso.com", address, "Your order has shipped")
        {
            PlainTextBody = "Your order is on its way.",
            OperationId = operationId
        };
        var status = await email.SendEmailAsync(message, cancellationToken);
        return status.OperationId;
    }
}
```

## What you can do

- Send email with attachments, and read or wait for the status of the send
- Send SMS to one or several numbers
- Read the delivery reports that Azure Event Grid sends to your application

A send status does not mean delivered; only a delivery report says that. Sends are not retried, so that nothing is sent twice.

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/communicationservices.md) for every method with an example.

## Permissions and costs

See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/communicationservices.md#permissions-and-costs) for the roles the application needs and how the service is billed.

## Errors

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. It does not carry addresses, numbers or message text.

## Connecting

Set `Endpoint` to sign in with managed identity, or `ConnectionString`. A configured Azure SDK client also works, and keeps its own retry settings.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
