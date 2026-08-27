using MaterialDefinitionService.Api.Contracts.Responses;
using MaterialDefinitionService.Application.Interfaces;
using MaterialDefinitionService.UnitTests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace MaterialDefinitionService.UnitTests.Services;

public class MaterialDefinitionServiceTests_Delete
{
    private readonly Mock<IKafkaProducer> _mockKafkaProducer;
    private readonly Mock<ILogger<Services.MaterialDefinitionService>> _mockLogger;

    public MaterialDefinitionServiceTests_Delete()
    {
        _mockKafkaProducer = new Mock<IKafkaProducer>();
        _mockLogger = new Mock<ILogger<Services.MaterialDefinitionService>>();
    }

    [Fact]
    public async Task DeleteAsync_WithExistingName_ShouldDeleteMaterialDefinition()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);

        // Act
        await service.DeleteAsync("TestMaterial001", "admin@example.com");

        // Assert
        var deletedItem = await context.MaterialDefinitions.FindAsync("TestMaterial001");
        Assert.Null(deletedItem);
        _mockKafkaProducer.Verify(x => x.PublishAsync(It.IsAny<MaterialDefinitionEvent>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingName_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.DeleteAsync("NonExistingName", "admin@example.com"));
    }

    [Fact]
    public async Task DeleteAsync_ShouldPublishDeleteEvent()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        MaterialDefinitionEvent? publishedEvent = null;

        _mockKafkaProducer
            .Setup(x => x.PublishAsync(It.IsAny<MaterialDefinitionEvent>()))
            .Callback<MaterialDefinitionEvent>(e => publishedEvent = e)
            .Returns(Task.CompletedTask);

        // Act
        await service.DeleteAsync("TestMaterial001", "admin@example.com");

        // Assert
        Assert.NotNull(publishedEvent);
        Assert.Equal("MaterialDefinition.deleted", publishedEvent.EventType);
        Assert.Equal("TestMaterial001", publishedEvent.MaterialDefinitionName);
        Assert.Equal("admin@example.com", publishedEvent.User);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveFromDatabase()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var initialCount = await context.MaterialDefinitions.CountAsync();

        // Act
        await service.DeleteAsync("TestMaterial001", "admin@example.com");

        // Assert
        var finalCount = await context.MaterialDefinitions.CountAsync();
        Assert.Equal(initialCount - 1, finalCount);
    }
}
