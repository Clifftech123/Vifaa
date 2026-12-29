using Azlume.Core.Domain.Abstractions;
using Azlume.Core.Domain.Models;
using Azlume.Tables;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class TableClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task QueryByPartitionKeyAsync_ShouldReturnEntitiesInPartition() {
        // Arrange
        var partitionKey = "France";
        var customer1 = new TestCustomerEntity {
            PartitionKey = partitionKey,
            RowKey = Guid.NewGuid().ToString(),
            Name = "Pierre Dubois",
            Email = "pierre@example.com",
            Age = 28
        };
        var customer2 = new TestCustomerEntity {
            PartitionKey = partitionKey,
            RowKey = Guid.NewGuid().ToString(),
            Name = "Marie Laurent",
            Email = "marie@example.com",
            Age = 32
        };

        await _tableClient!.InsertEntityAsync(TestTableName, customer1);
        await _tableClient.InsertEntityAsync(TestTableName, customer2);

        try {
            // Act
            var results = await _tableClient.QueryByPartitionKeyAsync<TestCustomerEntity>(
                TestTableName,
                partitionKey);

            // Assert
            results.Should().HaveCountGreaterOrEqualTo(2);
            results.Should().Contain(c => c.Name == "Pierre Dubois");
            results.Should().Contain(c => c.Name == "Marie Laurent");
            results.Should().OnlyContain(c => c.PartitionKey == partitionKey);
        }
        finally {
            await _tableClient!.DeleteEntityAsync(TestTableName, customer1.PartitionKey, customer1.RowKey);
            await _tableClient.DeleteEntityAsync(TestTableName, customer2.PartitionKey, customer2.RowKey);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task QueryEntitiesAsync_ShouldReturnAllEntities() {
        // Arrange
        var customer1 = new TestCustomerEntity {
            PartitionKey = "Spain",
            RowKey = Guid.NewGuid().ToString(),
            Name = "Carlos Garcia",
            Email = "carlos@example.com",
            Age = 45
        };
        var customer2 = new TestCustomerEntity {
            PartitionKey = "Italy",
            RowKey = Guid.NewGuid().ToString(),
            Name = "Giovanni Rossi",
            Email = "giovanni@example.com",
            Age = 38
        };

        await _tableClient!.InsertEntityAsync(TestTableName, customer1);
        await _tableClient.InsertEntityAsync(TestTableName, customer2);

        try {
            // Act
            var results = await _tableClient.QueryEntitiesAsync<TestCustomerEntity>(TestTableName);

            // Assert
            results.Should().HaveCountGreaterOrEqualTo(2);
            results.Should().Contain(c => c.Name == "Carlos Garcia");
            results.Should().Contain(c => c.Name == "Giovanni Rossi");
        }
        finally {
            await _tableClient!.DeleteEntityAsync(TestTableName, customer1.PartitionKey, customer1.RowKey);
            await _tableClient.DeleteEntityAsync(TestTableName, customer2.PartitionKey, customer2.RowKey);
        }
    }
}
