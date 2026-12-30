using Bogus;

namespace Vifaa.NotificationHubs.Tests.Unit;

internal static class TestData {
    public static Faker Faker() => new() { Random = new Randomizer(20261229) };

    public static string ConnectionString(string? key = null) =>
        $"Endpoint=sb://contoso.servicebus.windows.net/;SharedAccessKeyName=sender;SharedAccessKey={key ?? Faker().Random.AlphaNumeric(43) + "="}";

    public static NotificationHubsFcmV1Message Android(string text = "hello") =>
        new("""{"message":{"notification":{"body":"TEXT"}}}""".Replace("TEXT", text));
}
