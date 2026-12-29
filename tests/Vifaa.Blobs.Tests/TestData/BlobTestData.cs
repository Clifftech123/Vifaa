using Bogus;

namespace Vifaa.Blobs.Tests.TestData;

/// <summary>Realistic names and content for tests. The fixed seed makes every run use the same values.</summary>
internal sealed class BlobTestData {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private int _sequence;

    /// <summary>A blob name in a virtual folder, never the same twice from one instance.</summary>
    internal string BlobName(string extension = "txt") =>
        $"{_faker.Commerce.Department(1).ToLowerInvariant().Replace(' ', '-')}/{_faker.Random.AlphaNumeric(8)}-{++_sequence}.{extension}";

    internal byte[] Content(int length = 256) => _faker.Random.Bytes(length);

    internal string Text() => _faker.Lorem.Paragraph();

    internal Dictionary<string, string> Metadata() => new() {
        ["author"] = _faker.Name.FullName(),
        ["department"] = _faker.Commerce.Department(1)
    };
}
