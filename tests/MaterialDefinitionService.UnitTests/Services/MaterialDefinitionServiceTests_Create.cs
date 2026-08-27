using MaterialDefinitionService.Api.Contracts.Responses;
using MaterialDefinitionService.Application.Interfaces;
using MaterialDefinitionService.Services;
using MaterialDefinitionService.UnitTests.Helpers;
using Microsoft.Extensions.Logging;
using Moq;

namespace MaterialDefinitionService.UnitTests.Services;

public class MaterialDefinitionServiceTests_Create
{
    private readonly Mock<IKafkaProducer> _mockKafkaProducer;
    private readonly Mock<ILogger<Services.MaterialDefinitionService>> _mockLogger;

    public MaterialDefinitionServiceTests_Create()
    {
        _mockKafkaProducer = new Mock<IKafkaProducer>();
        _mockLogger = new Mock<ILogger<Services.MaterialDefinitionService>>();
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldCreateMaterialDefinition()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var requests = TestDataBuilder.CreateValidMaterialDefinitionRequests(1);

        // Act
        var result = await service.CreateAsync(requests, "test@example.com");

        // Assert
        Assert.Single(result);
        Assert.Equal(requests[0].Name, result[0].Name);
        Assert.Equal(requests[0].Description, result[0].Description);
        Assert.Equal("test@example.com", result[0].CreatedBy);
        _mockKafkaProducer.Verify(x => x.PublishAsync(It.IsAny<MaterialDefinitionEvent>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithMultipleValidRequests_ShouldCreateAllMaterialDefinitions()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var requests = TestDataBuilder.CreateValidMaterialDefinitionRequests(3);

        // Act
        var result = await service.CreateAsync(requests, "test@example.com");

        // Assert
        Assert.Equal(3, result.Count);
        _mockKafkaProducer.Verify(x => x.PublishAsync(It.IsAny<MaterialDefinitionEvent>()), Times.Exactly(3));
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateNamesInRequest_ShouldThrowException()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var requests = new[]
        {
            TestDataBuilder.CreateValidMaterialDefinitionRequest("DuplicateName"),
            TestDataBuilder.CreateValidMaterialDefinitionRequest("DuplicateName")
        }.ToList();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(requests, "test@example.com"));
    }

    [Fact]
    public async Task CreateAsync_WithExistingName_ShouldThrowException()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var requests = TestDataBuilder.CreateValidMaterialDefinitionRequests(1);
        requests[0].Name = "TestMaterial001"; // Existing name from seed data

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(requests, "test@example.com"));
    }

    [Fact]
    public async Task CreateAsync_ShouldSetAuditFields()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var requests = TestDataBuilder.CreateValidMaterialDefinitionRequests(1);
        var userId = "admin@example.com";

        // Act
        var result = await service.CreateAsync(requests, userId);

        // Assert
        Assert.Equal(userId, result[0].CreatedBy);
        Assert.Equal(userId, result[0].UpdatedBy);
        Assert.True(result[0].CreatedOn <= DateTime.UtcNow);
        Assert.True(result[0].UpdatedOn <= DateTime.UtcNow);
    }
}
