using Azlume.Core.Domain.Abstractions;
using Azlume.Core.Domain.Models;
using Azlume.Tables;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class TableClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task InsertEntityAsync_ShouldInsertEntity_Successfully() {
        // Arrange
        var customer = new TestCustomerEntity {
            PartitionKey = "USA",
            RowKey = Guid.NewGuid().ToString(),
            Name = "John Doe",
            Email = "john@example.com",
            Age = 30
        };

        try {
            // Act
            await _tableClient!.InsertEntityAsync(TestTableName, customer);

            // Assert - Verify entity exists
            var retrieved = await _tableClient.GetEntityAsync<TestCustomerEntity>(
                TestTableName,
                customer.PartitionKey,
                customer.RowKey);

            retrieved.Should().NotBeNull();
            retrieved.Name.Should().Be(customer.Name);
            retrieved.Email.Should().Be(customer.Email);
            retrieved.Age.Should().Be(customer.Age);
        }
        finally {
            // Cleanup
            await _tableClient!.DeleteEntityAsync(TestTableName, customer.PartitionKey, customer.RowKey);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UpsertEntityAsync_ShouldInsertEntity_WhenEntityDoesNotExist() {
        // Arrange
        var customer = new TestCustomerEntity {
            PartitionKey = "UK",
            RowKey = Guid.NewGuid().ToString(),
            Name = "Jane Smith",
            Email = "jane@example.com",
            Age = 25
        };

        try {
            // Act
            await _tableClient!.UpsertEntityAsync(TestTableName, customer);

            // Assert
            var retrieved = await _tableClient.GetEntityAsync<TestCustomerEntity>(
                TestTableName,
                customer.PartitionKey,
                customer.RowKey);

            retrieved.Should().NotBeNull();
            retrieved.Name.Should().Be(customer.Name);
        }
        finally {
            await _tableClient!.DeleteEntityAsync(TestTableName, customer.PartitionKey, customer.RowKey);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UpsertEntityAsync_ShouldUpdateEntity_WhenEntityExists() {
        // Arrange
        var customer = new TestCustomerEntity {
            PartitionKey = "Canada",
            RowKey = Guid.NewGuid().ToString(),
            Name = "Bob Johnson",
            Email = "bob@example.com",
            Age = 35
        };

        await _tableClient!.InsertEntityAsync(TestTableName, customer);

        try {
            // Act - Update the entity
            customer.Name = "Bob Johnson Updated";
            customer.Age = 36;
            await _tableClient.UpsertEntityAsync(TestTableName, customer);

            // Assert
            var retrieved = await _tableClient.GetEntityAsync<TestCustomerEntity>(
                TestTableName,
                customer.PartitionKey,
                customer.RowKey);

            retrieved.Name.Should().Be("Bob Johnson Updated");
            retrieved.Age.Should().Be(36);
        }
        finally {
            await _tableClient!.DeleteEntityAsync(TestTableName, customer.PartitionKey, customer.RowKey);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetEntityAsync_ShouldReturnEntity_WhenEntityExists() {
        // Arrange
        var customer = new TestCustomerEntity {
            PartitionKey = "Germany",
            RowKey = Guid.NewGuid().ToString(),
            Name = "Hans Mueller",
            Email = "hans@example.com",
            Age = 40
        };

        await _tableClient!.InsertEntityAsync(TestTableName, customer);

        try {
            // Act
            var retrieved = await _tableClient.GetEntityAsync<TestCustomerEntity>(
                TestTableName,
                customer.PartitionKey,
                customer.RowKey);

            // Assert
            retrieved.Should().NotBeNull();
            retrieved.PartitionKey.Should().Be(customer.PartitionKey);
            retrieved.RowKey.Should().Be(customer.RowKey);
            retrieved.Name.Should().Be(customer.Name);
            retrieved.Email.Should().Be(customer.Email);
        }
        finally {
            await _tableClient!.DeleteEntityAsync(TestTableName, customer.PartitionKey, customer.RowKey);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UpdateEntityAsync_ShouldUpdateEntity_Successfully() {
        // Arrange
        var customer = new TestCustomerEntity {
            PartitionKey = "Japan",
            RowKey = Guid.NewGuid().ToString(),
            Name = "Yuki Tanaka",
            Email = "yuki@example.com",
            Age = 27
        };

        await _tableClient!.InsertEntityAsync(TestTableName, customer);

        try {
            // Retrieve to get ETag
            var retrieved = await _tableClient.GetEntityAsync<TestCustomerEntity>(
                TestTableName,
                customer.PartitionKey,
                customer.RowKey);

            // Act - Update the entity
            retrieved.Name = "Yuki Tanaka Updated";
            retrieved.Age = 28;
            await _tableClient.UpdateEntityAsync(TestTableName, retrieved, retrieved.ETag);

            // Assert
            var updated = await _tableClient.GetEntityAsync<TestCustomerEntity>(
                TestTableName,
                customer.PartitionKey,
                customer.RowKey);

            updated.Name.Should().Be("Yuki Tanaka Updated");
            updated.Age.Should().Be(28);
        }
        finally {
            await _tableClient!.DeleteEntityAsync(TestTableName, customer.PartitionKey, customer.RowKey);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task DeleteEntityAsync_ShouldDeleteEntity_Successfully() {
        // Arrange
        var customer = new TestCustomerEntity {
            PartitionKey = "Australia",
            RowKey = Guid.NewGuid().ToString(),
            Name = "Jack Wilson",
            Email = "jack@example.com",
            Age = 33
        };

        await _tableClient!.InsertEntityAsync(TestTableName, customer);

        // Act
        await _tableClient.DeleteEntityAsync(TestTableName, customer.PartitionKey, customer.RowKey);

        // Assert - Try to get entity, should return null (Azurite returns null instead of throwing)
        var result = await _tableClient.GetEntityAsync<TestCustomerEntity>(
            TestTableName,
            customer.PartitionKey,
            customer.RowKey);

        result.Should().BeNull();
    }
}
