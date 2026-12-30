# Vifaa Communication Services guide

One section per method of `ICommunicationEmailClient` and `ICommunicationSmsClient`, and one for delivery reports. In the examples, `email` and `sms` are those interfaces.

## Retirement: read this first

Microsoft is [retiring Azure Communication Services Email and SMS](https://learn.microsoft.com/azure/communication-services/acs-retirement-and-breaking-changes-guide). The guide, as announced in September 2026, says:

- Both stop working after **30 September 2028**.
- **New sign-ups are limited**: since 23 October 2026 Microsoft limits who can start using, or use more of, the retiring services. More limits can follow at any time.
- Microsoft recommends moving away before the date, and not starting new solutions on them.

Use this package to run or improve an application that already uses these services. For something new, choose another provider. The retirement guide lists alternatives.

## Permissions and costs

With `Endpoint`, the application signs in with `DefaultAzureCredential`. Its identity needs a role on the Communication Services resource. Microsoft's guides use the built-in **Communication and Email Service Owner** role, which gives access to all Communication and Email service operations, so it is more than sending needs; a [custom role](https://learn.microsoft.com/azure/communication-services/quickstarts/email/send-email-smtp/smtp-authentication) can narrow it. A connection string holds an access key with full access to the resource: keep it in a secret store.

Email needs a verified sender domain [connected to the resource](https://learn.microsoft.com/azure/communication-services/quickstarts/email/connect-email-communication-resource). SMS needs a sender number, short code or alphanumeric sender ID on the resource.

Both are paid for each use. Email is billed for each recipient and by the data sent; see [email pricing](https://learn.microsoft.com/azure/communication-services/concepts/email-pricing). SMS is billed for each message segment, by destination, and some carriers add a fee; see [SMS pricing](https://learn.microsoft.com/azure/communication-services/concepts/sms-pricing). Event Grid, used for delivery reports, is [billed separately](https://azure.microsoft.com/pricing/details/event-grid/). The service also [limits how often](https://learn.microsoft.com/azure/communication-services/concepts/service-limits) you may send and read a status.

## Setup

```csharp
using Vifaa;
using Vifaa.CommunicationServices;        // ICommunicationEmailClient, ICommunicationSmsClient
using Vifaa.CommunicationServices.Models; // CommunicationEmailMessage

var endpoint = new Uri("https://contoso.communication.azure.com");
builder.Services.AddVifaa()
    .AddCommunicationEmail(options => options.Endpoint = endpoint)
    .AddCommunicationSms(options => options.Endpoint = endpoint);
```

Register only the one you use. Set `Endpoint` or `ConnectionString`, not both. Failed requests throw `AzureServiceException`; it does not carry addresses, numbers or message text.

[SendEmailAsync](#sendemailasync), [GetEmailStatusAsync](#getemailstatusasync), [WaitForEmailAsync](#waitforemailasync), [SendSmsAsync](#sendsmsasync), [SendSmsToRecipientsAsync](#sendsmstorecipientsasync), [Delivery reports](#delivery-reports)

## Sending once

A send is never retried by a client that Vifaa creates, because a repeated request could send a second email or message. Reading an email status is retried with your Vifaa retry settings. A throttled send (HTTP 429) is reported to you as `AzureServiceException`; wait before you decide to send again, and note that Microsoft says throttled SMS messages can be queued and sent later.

When a send ends in a timeout, a lost connection or a cancellation, you do not know whether the service accepted it.

- **Email:** set `OperationId` yourself and store it before sending. Afterwards, ask `GetEmailStatusAsync` about it. A status means the service has the request. An error does not prove that it does not.
- **SMS:** there is nothing to ask. A delivery report can arrive later if you asked for one. Sending again can send the message twice.

If you pass your own Azure SDK client, with `FromClient`, a factory or your own registration, **its** retry settings apply, and by default the SDK retries sends. The SDK repeats the same operation or request identifier on a retry, but do not rely on the service to drop the duplicate. Set `Retry.MaxRetries = 0` on the client options to send once.

## SendEmailAsync

Asks the service to send one email. It returns when the request is accepted, not when the email is sent.

```csharp
var message = new CommunicationEmailMessage("donotreply@contoso.com", "customer@example.com", "Your order has shipped")
{
    PlainTextBody = "Order 1001 is on its way.",
    HtmlBody = "<p>Order 1001 is on its way.</p>",
    OperationId = Guid.NewGuid() // store this with the order before sending
};
message.Attachments.Add(new CommunicationEmailAttachment("order.txt", "text/plain", BinaryData.FromString("1001")));

CommunicationEmailStatus sent = await email.SendEmailAsync(message);
```

Encode any text from users before you put it in `HtmlBody`. A new email needs a new `OperationId`.

## GetEmailStatusAsync

Reads how far the send operation has got.

```csharp
CommunicationEmailStatus status = await email.GetEmailStatusAsync(sent.OperationId);
if (status.State == CommunicationEmailState.Failed)
    Console.WriteLine($"{status.OperationId} failed: {status.ErrorCode}");
```

| State | Meaning |
| --- | --- |
| `NotStarted`, `Running` | The service has not finished. |
| `OutForDelivery` | The operation succeeded and the email is out for delivery. It may still bounce, be filtered or be suppressed. |
| `Failed` | The email was not sent. `ErrorCode` says why, when the service says. |
| `Canceled` | The service cancelled the operation. |
| `Unknown` | The service sent a state this version does not know. |

**No state means delivered.** For that, use [delivery reports](#delivery-reports).

## WaitForEmailAsync

Reads the status until the operation finishes. It has no time limit of its own, so give it a token.

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
var finished = await email.WaitForEmailAsync(sent.OperationId, TimeSpan.FromSeconds(10), timeout.Token);
```

Each question counts against the status rate limit. For many emails, prefer delivery reports.

## SendSmsAsync

Sends one message to one number in E.164 format. It throws if the service does not accept the recipient.

```csharp
CommunicationSmsResult result = await sms.SendSmsAsync("+12025550100", "+12025550101", "Your code is 123456",
    new CommunicationSmsSendOptions { EnableDeliveryReport = true, Tag = "sign-in" });
string? messageId = result.MessageId; // match this with the delivery report
```

Accepted does not mean delivered.

## SendSmsToRecipientsAsync

Sends the same message to several numbers. Check every result.

```csharp
var results = await sms.SendSmsToRecipientsAsync("+12025550100", ["+12025550101", "+12025550102"], "We open at 9.");
var rejected = results.Where(item => !item.Accepted).ToList();
```

`To` and `ErrorMessage` can hold a phone number, so keep them out of logs.

## Delivery reports

Neither SDK can tell you whether an email or SMS message was delivered. The service publishes that through Azure Event Grid:

- [Email events](https://learn.microsoft.com/azure/event-grid/communication-services-email-events): `EmailDeliveryReportReceived`. Its `messageId` is the email's operation identifier.
- [SMS events](https://learn.microsoft.com/azure/event-grid/communication-services-telephony-sms-events): `SMSDeliveryReportReceived`, with `Delivered` or `Failed`. Set `EnableDeliveryReport` when you send.

Create an Event Grid subscription on the Communication Services resource. `CommunicationDeliveryReport.ParseEvents` reads the request body your endpoint receives:

```csharp
app.MapPost("/delivery-reports", async (HttpRequest request) =>
{
    // Authenticate the caller first, and answer Event Grid's subscription validation.
    BinaryData body = await BinaryData.FromStreamAsync(request.Body);
    foreach (var report in CommunicationDeliveryReport.ParseEvents(body))
        Console.WriteLine($"{report.Channel} {report.MessageId}: {report.Status}");
    return Results.Ok();
});
```

The method only reads the text. It does not check who sent it and does not answer [subscription validation](https://learn.microsoft.com/azure/event-grid/end-point-validation-event-grid-events-schema); it leaves that event out of its result. Secure the endpoint as [Microsoft describes](https://learn.microsoft.com/azure/event-grid/secure-webhook-delivery). Event Grid can deliver an event more than once, so make your handling safe to repeat.
