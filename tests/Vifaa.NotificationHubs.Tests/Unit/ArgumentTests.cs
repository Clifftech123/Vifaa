namespace Vifaa.NotificationHubs.Tests.Unit;

/// <summary>The SDK is mocked: bad arguments never reach it.</summary>
[Trait("Category", "Unit")]
public class ArgumentTests {
    private readonly Mock<INotificationHubClient> _sdk = new(MockBehavior.Strict);

    private NotificationHubsPushClient Client() => NotificationHubsPushClient.FromClient(_sdk.Object);

    private static string Join(int count, string separator) => string.Join(separator, Enumerable.Range(0, count).Select(i => $"t{i}"));

    [Theory]
    [InlineData("")]
    [InlineData("two words")]
    [InlineData("a||b")]
    [InlineData("!a")]
    [InlineData("a,b")]
    [InlineData("a\nb")]
    [InlineData("café")]
    [InlineData("$Other:{a}")]
    [InlineData("$UserId:{}")]
    public async Task InvalidTagsAreRejected(string tag) =>
        await Assert.ThrowsAsync<ArgumentException>(() => Client().SendNotificationAsync(TestData.Android(), [tag]));

    [Fact]
    public async Task TagLengthAndCountAreLimited() {
        _sdk.Setup(x => x.SendNotificationAsync(It.IsAny<Notification>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TaskCanceledException());
        // A valid call reaches the mock, whose timeout becomes a service failure.
        await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendNotificationAsync(TestData.Android(), [new string('a', 120)]));
        await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendNotificationAsync(TestData.Android(), Join(20, ",").Split(',')));

        await Assert.ThrowsAsync<ArgumentException>(() => Client().SendNotificationAsync(TestData.Android(), [new string('a', 121)]));
        await Assert.ThrowsAsync<ArgumentException>(() => Client().SendNotificationAsync(TestData.Android(), Join(21, ",").Split(',')));
        await Assert.ThrowsAsync<ArgumentException>(() => Client().SendNotificationAsync(TestData.Android(), []));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Client().SendNotificationAsync(TestData.Android(), null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Client().SendNotificationAsync(null!, ["a"]));
    }

    [Theory]
    [InlineData("a")]
    [InlineData(" a&&b ")]
    [InlineData("!(a || b) && c")]
    [InlineData("!!a")]
    [InlineData("((a))")]
    [InlineData("$InstallationId:{4f1c-9a} && follows_#1")]
    public async Task ValidExpressionsAreSent(string expression) {
        _sdk.Setup(x => x.SendNotificationAsync(It.IsAny<Notification>(), expression, default))
            .ThrowsAsync(new HttpRequestException());

        await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendNotificationToTagExpressionAsync(TestData.Android(), expression));
    }

    [Theory]
    [InlineData(20, " || ", true)]
    [InlineData(21, " || ", false)]
    [InlineData(10, " && ", true)]
    [InlineData(11, " && ", false)]
    public async Task ExpressionLimitsFollowTheOperators(int count, string separator, bool allowed) =>
        await CheckLimit(Join(count, separator), allowed);

    [Theory]
    [InlineData("a || b || c || d || e && f", true)]
    [InlineData("a || b || c || d || e || f && g", false)]
    [InlineData("!a || b || c || d || e || f", true)]
    [InlineData("!a || b || c || d || e || f || g", false)]
    public async Task MixedExpressionsAllowSixTags(string expression, bool allowed) => await CheckLimit(expression, allowed);

    private async Task CheckLimit(string expression, bool allowed) {
        _sdk.Setup(x => x.SendNotificationAsync(It.IsAny<Notification>(), It.IsAny<string>(), default))
            .ThrowsAsync(new HttpRequestException());
        var send = () => Client().SendNotificationToTagExpressionAsync(TestData.Android(), expression);
        if (allowed) await Assert.ThrowsAsync<AzureServiceException>(send);
        else await Assert.ThrowsAsync<ArgumentException>(send);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a &&")]
    [InlineData("&& a")]
    [InlineData("a b")]
    [InlineData("a & b")]
    [InlineData("(a")]
    [InlineData("a)")]
    [InlineData("()")]
    [InlineData("a!")]
    [InlineData("a ||\nb")]
    public async Task MalformedExpressionsAreRejected(string expression) =>
        await Assert.ThrowsAsync<ArgumentException>(() => Client().SendNotificationToTagExpressionAsync(TestData.Android(), expression));

    [Fact]
    public async Task DeepNestingIsRejected() {
        foreach (var expression in new[] { new string('(', 3000) + "a", new string('!', 3000) + "a", new string('a', 5000) })
            await Assert.ThrowsAsync<ArgumentException>(() => Client().SendNotificationToTagExpressionAsync(TestData.Android(), expression));
    }

    [Theory]
    [InlineData("not json s3cret")]
    [InlineData("[]")]
    [InlineData("{\"data\":{\"s3cret\":1}}")]
    [InlineData("{\"message\":\"s3cret\"}")]
    public void AnFcmPayloadNeedsAMessageObjectAndIsNotQuoted(string payload) {
        var error = Assert.Throws<ArgumentException>(() => new NotificationHubsFcmV1Message(payload));

        Assert.DoesNotContain("s3cret", error.ToString());
    }

    [Fact]
    public void OtherMessagesAreChecked() {
        Assert.Throws<ArgumentException>(() => new NotificationHubsAppleMessage("\"text\""));
        Assert.Throws<ArgumentNullException>(() => new NotificationHubsAppleMessage(null!));
        Assert.Throws<ArgumentException>(() => new NotificationHubsTemplateMessage(new Dictionary<string, string>()));
        Assert.Throws<ArgumentException>(() => new NotificationHubsTemplateMessage(new Dictionary<string, string> { ["a"] = "1", ["A"] = "2" }));
        Assert.Throws<ArgumentException>(() => new NotificationHubsTemplateMessage(new Dictionary<string, string> { ["a"] = null! }));
        Assert.DoesNotContain("s3cret", TestData.Android("s3cret").ToString());
    }

    [Fact]
    public async Task InvalidAppleSettingsAreRejected() {
        NotificationHubsAppleMessage[] messages = [
            new("{}") { PushType = NotificationHubsApplePushType.Background, Priority = NotificationHubsApplePriority.Immediate },
            new("{}") { PushType = (NotificationHubsApplePushType)9 },
            new("{}") { Priority = (NotificationHubsApplePriority)3 },
            new("{}") { ExpiresOn = new DateTimeOffset(2040, 1, 1, 0, 0, 0, TimeSpan.Zero) },
            new("{}") { CollapseId = "a\r\nb" }
        ];

        foreach (var message in messages)
            await Assert.ThrowsAsync<ArgumentException>(() => Client().SendNotificationAsync(message, ["a"]));
    }
}
