using MaterialDefinitionService.Api.Contracts.Responses;
using MaterialDefinitionService.Application.Interfaces;
using MaterialDefinitionService.UnitTests.Helpers;
using Microsoft.Extensions.Logging;
using Moq;

namespace MaterialDefinitionService.UnitTests.Services;

public class MaterialDefinitionServiceTests_Update
{
    private readonly Mock<IKafkaProducer> _mockKafkaProducer;
    private readonly Mock<ILogger<Services.MaterialDefinitionService>> _mockLogger;

    public MaterialDefinitionServiceTests_Update()
    {
        _mockKafkaProducer = new Mock<IKafkaProducer>();
        _mockLogger = new Mock<ILogger<Services.MaterialDefinitionService>>();
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_ShouldUpdateMaterialDefinition()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var updateRequest = TestDataBuilder.CreateValidUpdateRequest();

        // Act
        var result = await service.UpdateAsync("TestMaterial001", updateRequest, "admin@example.com");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("TestMaterial001", result.Name);
        Assert.Equal(updateRequest.Description, result.Description);
        Assert.Equal(updateRequest.IsSerialized, result.IsSerialized);
        Assert.Equal("admin@example.com", result.UpdatedBy);
        _mockKafkaProducer.Verify(x => x.PublishAsync(It.IsAny<MaterialDefinitionEvent>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistingName_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var updateRequest = TestDataBuilder.CreateValidUpdateRequest();

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.UpdateAsync("NonExistingName", updateRequest, "admin@example.com"));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateAuditFields()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var updateRequest = TestDataBuilder.CreateValidUpdateRequest();
        var originalCreatedBy = "test@example.com";
        var updatedBy = "admin@example.com";

        // Act
        var result = await service.UpdateAsync("TestMaterial001", updateRequest, updatedBy);

        // Assert
        Assert.Equal(originalCreatedBy, result.CreatedBy); // CreatedBy should not change
        Assert.Equal(updatedBy, result.UpdatedBy); // UpdatedBy should change
        Assert.True(result.UpdatedOn > result.CreatedOn); // UpdatedOn should be later than CreatedOn
    }

    [Fact]
    public async Task UpdateAsync_WithNullFields_ShouldNotUpdateThoseFields()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        
        var updateRequest = new Api.Contracts.Requests.UpdateMaterialDefinitionRequest
        {
            Description = null,
            IsSerialized = null,
            MaterialDefinitionProperties = null
        };

        var originalDescription = "Test material 1";

        // Act
        var result = await service.UpdateAsync("TestMaterial001", updateRequest, "admin@example.com");

        // Assert
        Assert.Equal(originalDescription, result.Description); // Should remain unchanged
    }
}
