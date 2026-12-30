using System.Runtime.Serialization;
using Bogus;

namespace Vifaa.Tables.Tests.TestData;

public enum Tier { Basic, Gold }

/// <summary>An entity with every kind of property the mapper treats specially.</summary>
public class Customer : TableStorageEntity {
    public string? Name { get; set; }
    public int? Visits { get; set; }
    public double Score { get; set; }
    public decimal Balance { get; set; }
    public short Floor { get; set; }
    public float Ratio { get; set; }
    public Tier Tier { get; set; }
    public TimeSpan SessionLength { get; set; }
    public DateTime JoinedOn { get; set; } = DateTime.UnixEpoch;
    public BinaryData? Avatar { get; set; }

    [DataMember(Name = "Mail")]
    public string? Email { get; set; }

    [IgnoreDataMember]
    public List<string> Notes { get; set; } = new();
}

/// <summary>Realistic entities. The fixed seed makes every run use the same values.</summary>
internal sealed class CustomerTestData {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };

    internal Customer Customer(string partitionKey = "gh") => new() {
        PartitionKey = partitionKey,
        RowKey = _faker.Random.Guid().ToString("N"),
        Name = _faker.Name.FullName(),
        Email = _faker.Internet.Email(),
        Visits = _faker.Random.Int(1, 500),
        Score = _faker.Random.Double(),
        Balance = _faker.Finance.Amount(),
        Floor = (short)_faker.Random.Int(1, 90),
        Ratio = _faker.Random.Float(),
        Tier = Tier.Gold,
        SessionLength = TimeSpan.FromSeconds(_faker.Random.Int(60, 100_000)),
        JoinedOn = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc),
        Avatar = BinaryData.FromBytes(_faker.Random.Bytes(32))
    };
}
