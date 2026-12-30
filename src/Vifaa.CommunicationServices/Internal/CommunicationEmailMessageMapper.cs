namespace Vifaa.CommunicationServices.Internal;

/// <summary>Checks an email and turns it into the SDK's <see cref="EmailMessage"/>.</summary>
internal static class CommunicationEmailMessageMapper {
    internal static EmailMessage ToEmailMessage(CommunicationEmailMessage message) {
        Require(!string.IsNullOrWhiteSpace(message.SenderAddress), "Set SenderAddress.");
        Require(!string.IsNullOrWhiteSpace(message.Subject), "Set Subject.");
        Require(!string.IsNullOrEmpty(message.PlainTextBody) || !string.IsNullOrEmpty(message.HtmlBody),
            "Set PlainTextBody or HtmlBody.");
        Require(message.To.Count + message.Cc.Count + message.Bcc.Count > 0, "Add at least one recipient.");

        var email = new EmailMessage(message.SenderAddress,
            new EmailRecipients(ToEmailAddresses(message.To), ToEmailAddresses(message.Cc), ToEmailAddresses(message.Bcc)),
            new EmailContent(message.Subject) { PlainText = message.PlainTextBody, Html = message.HtmlBody });
        foreach (var address in ToEmailAddresses(message.ReplyTo)) email.ReplyTo.Add(address);
        foreach (var attachment in message.Attachments) {
            Require(attachment != null, "An attachment is null.");
            email.Attachments.Add(new EmailAttachment(attachment!.Name, attachment.ContentType, attachment.Content) {
                ContentId = attachment.ContentId
            });
        }
        foreach (var header in message.Headers) email.Headers.Add(header.Key, header.Value);
        if (message.DisableEngagementTracking != null) email.UserEngagementTrackingDisabled = message.DisableEngagementTracking;
        return email;
    }

    private static List<EmailAddress> ToEmailAddresses(IList<CommunicationEmailAddress> addresses) => addresses
        .Select(address => {
            Require(address != null, "A recipient or reply address is null.");
            return new EmailAddress(address!.Address, address.DisplayName);
        })
        .ToList();

    private static void Require(bool condition, string problem) {
        if (!condition) throw new ArgumentException(problem, "message");
    }
}
