namespace Vifaa.CommunicationServices.Tests.Unit;

/// <summary>The bodies follow the examples in the Event Grid event schemas on Microsoft Learn.</summary>
[Trait("Category", "Unit")]
public class DeliveryReportTests {
    private static IReadOnlyList<CommunicationDeliveryReport> Parse(string body) =>
        CommunicationDeliveryReport.ParseEvents(BinaryData.FromString(body));

    [Fact]
    public void EmailAndSmsReportsAreReadAndOtherEventsLeftOut() {
        var reports = Parse("""
            [
              {"eventType":"Microsoft.Communication.EmailDeliveryReportReceived","data":{"sender":"a@example.com",
                "recipient":"b@example.com","messageId":"e1","status":"Bounced",
                "deliveryStatusDetails":{"statusMessage":"no such mailbox"},"deliveryAttemptTimeStamp":"2020-09-18T00:22:20+00:00"}},
              {"eventType":"Microsoft.Communication.SMSDeliveryReportReceived","data":{"messageId":"s1","from":"12025550100",
                "to":"+12025550101","deliveryStatus":"Delivered","deliveryStatusDetails":"No error.",
                "receivedTimestamp":"2020-09-18T00:22:20Z","Tag":"order"}},
              {"eventType":"Microsoft.EventGrid.SubscriptionValidationEvent","data":{"validationCode":"x"}}
            ]
            """);

        Assert.Equal(2, reports.Count);
        Assert.Equal((CommunicationDeliveryChannel.Email, "e1", "b@example.com", "Bounced", false, "no such mailbox"),
            (reports[0].Channel, reports[0].MessageId, reports[0].Recipient, reports[0].Status, reports[0].IsDelivered, reports[0].StatusDetails));
        Assert.Equal((CommunicationDeliveryChannel.Sms, "s1", "+12025550101", true, "order", "No error."),
            (reports[1].Channel, reports[1].MessageId, reports[1].Recipient, reports[1].IsDelivered, reports[1].Tag, reports[1].StatusDetails));
        Assert.Equal(new DateTimeOffset(2020, 9, 18, 0, 22, 20, TimeSpan.Zero), reports[1].Timestamp);
    }

    [Fact]
    public void ASingleCloudEventIsRead() {
        var report = Assert.Single(Parse("""
            {"type":"Microsoft.Communication.SMSDeliveryReportReceived",
             "data":{"messageId":"s1","to":"+12025550101","deliveryStatus":"Failed"}}
            """));

        Assert.False(report.IsDelivered);
        Assert.Null(report.Timestamp);
    }

    [Theory]
    [InlineData("b@example.com is not json")]
    [InlineData("[1]")]
    [InlineData("""{"eventType":"Microsoft.Communication.EmailDeliveryReportReceived","data":{"recipient":"b@example.com"}}""")]
    public void ABadBodyThrowsWithoutQuotingIt(string body) {
        var error = Assert.Throws<FormatException>(() => Parse(body));

        Assert.DoesNotContain("b@example.com", error.ToString());
    }

    [Fact]
    public void TextThatIsNotValidUnicodeIsAFormatError() {
        var body = BinaryData.FromString("{\"eventType\":\"\\uD800\"}");

        Assert.Throws<FormatException>(() => CommunicationDeliveryReport.ParseEvents(body));
    }
}
