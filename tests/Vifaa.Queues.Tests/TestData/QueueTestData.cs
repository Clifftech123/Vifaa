using Bogus;

namespace Vifaa.Queues.Tests.TestData;

/// <summary>Realistic message content for tests. The fixed seed makes every run use the same values.</summary>
internal sealed class QueueTestData {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };

    internal string Text() => $"{_faker.Commerce.ProductName()} x{_faker.Random.Int(1, 20)}";

    internal List<string> Texts(int count) => Enumerable.Range(0, count).Select(_ => Text()).ToList();

    internal byte[] Content(int length = 128) => _faker.Random.Bytes(length);
}
