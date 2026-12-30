using System.Text.Json;

namespace Vifaa.CommunicationServices.Internal;

/// <summary>Reads delivery reports out of Event Grid and CloudEvents JSON.</summary>
internal static class CommunicationDeliveryReportParser {
    private const string EmailEvent = "Microsoft.Communication.EmailDeliveryReportReceived";
    private const string SmsEvent = "Microsoft.Communication.SMSDeliveryReportReceived";

    internal static IReadOnlyList<CommunicationDeliveryReport> Parse(BinaryData body) {
        JsonDocument document;
        try {
            var bytes = body.ToMemory();
            // Some senders start the body with a byte order mark, which the parser does not accept.
            if (bytes.Span.StartsWith(new byte[] { 0xEF, 0xBB, 0xBF })) bytes = bytes.Slice(3);
            document = JsonDocument.Parse(bytes);
        }
        // The parser's message quotes the body, which holds personal data.
        catch (JsonException) {
            throw new FormatException("The body is not JSON.");
        }

        using (document) {
            try {
                return Read(document);
            }
            // Text that is not valid Unicode is only found when it is read. The message could quote it.
            catch (InvalidOperationException) {
                throw new FormatException("The body holds text that is not valid.");
            }
        }
    }

    private static IReadOnlyList<CommunicationDeliveryReport> Read(JsonDocument document) {
        var root = document.RootElement;
        var events = root.ValueKind == JsonValueKind.Array ? root.EnumerateArray().ToList() : new List<JsonElement> { root };
        var reports = new List<CommunicationDeliveryReport>();
        foreach (var item in events) {
            if (item.ValueKind != JsonValueKind.Object) throw new FormatException("The body does not hold events.");
            var type = Text(item, "eventType") ?? Text(item, "type");
            if (type == EmailEvent) reports.Add(ToReport(item, CommunicationDeliveryChannel.Email));
            else if (type == SmsEvent) reports.Add(ToReport(item, CommunicationDeliveryChannel.Sms));
        }
        return reports;
    }

    private static CommunicationDeliveryReport ToReport(JsonElement item, CommunicationDeliveryChannel channel) {
        if (!item.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object) throw Incomplete();
        var email = channel == CommunicationDeliveryChannel.Email;
        var messageId = Text(data, "messageId") ?? throw Incomplete();
        var recipient = Text(data, email ? "recipient" : "to") ?? throw Incomplete();
        var status = Text(data, email ? "status" : "deliveryStatus") ?? throw Incomplete();
        // Email wraps the details in an object; SMS sends them as text.
        var details = data.TryGetProperty("deliveryStatusDetails", out var value) && value.ValueKind == JsonValueKind.Object
            ? Text(value, "statusMessage")
            : Text(data, "deliveryStatusDetails");
        var time = Text(data, email ? "deliveryAttemptTimeStamp" : "receivedTimestamp");
        return new CommunicationDeliveryReport(channel, messageId, recipient, status, details,
            // The published SMS example spells it "Tag".
            email ? null : Text(data, "tag") ?? Text(data, "Tag"),
            DateTimeOffset.TryParse(time, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal, out var timestamp) ? timestamp : null);
    }

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var property) && property.ValueKind == JsonValueKind.String ? property.GetString() : null;

    private static FormatException Incomplete() => new("A delivery report is missing a required value.");
}
