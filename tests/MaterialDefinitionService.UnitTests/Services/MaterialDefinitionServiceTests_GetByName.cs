using MaterialDefinitionService.Application.Interfaces;
using MaterialDefinitionService.UnitTests.Helpers;
using Microsoft.Extensions.Logging;
using Moq;

namespace MaterialDefinitionService.UnitTests.Services;

public class MaterialDefinitionServiceTests_GetByName
{
    private readonly Mock<IKafkaProducer> _mockKafkaProducer;
    private readonly Mock<ILogger<Services.MaterialDefinitionService>> _mockLogger;

    public MaterialDefinitionServiceTests_GetByName()
    {
        _mockKafkaProducer = new Mock<IKafkaProducer>();
        _mockLogger = new Mock<ILogger<Services.MaterialDefinitionService>>();
    }

    [Fact]
    public async Task GetByNameAsync_WithExistingName_ShouldReturnMaterialDefinition()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);

        // Act
        var result = await service.GetByNameAsync("TestMaterial001");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("TestMaterial001", result.Name);
        Assert.Equal("Test material 1", result.Description);
    }

    [Fact]
    public async Task GetByNameAsync_WithNonExistingName_ShouldReturnNull()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);

        // Act
        var result = await service.GetByNameAsync("NonExistingName");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByNameAsync_ShouldReturnCompleteEntity()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);

        // Act
        var result = await service.GetByNameAsync("TestMaterial001");

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Name);
        Assert.NotNull(result.Description);
        Assert.NotNull(result.CreatedBy);
        Assert.NotNull(result.UpdatedBy);
        Assert.True(result.CreatedOn <= DateTime.UtcNow);
        Assert.True(result.UpdatedOn <= DateTime.UtcNow);
    }

    [Fact]
    public async Task GetByNameAsync_WithMaterialDefinitionProperties_ShouldReturnProperties()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);

        // Act
        var result = await service.GetByNameAsync("TestMaterial001");

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.MaterialDefinitionProperties);
        var properties = result.GetPropertiesAsDictionary();
        Assert.NotNull(properties);
    }
}
