using MaterialDefinitionService.Application.Interfaces;
using MaterialDefinitionService.UnitTests.Helpers;
using Microsoft.Extensions.Logging;
using Moq;

namespace MaterialDefinitionService.UnitTests.Services;

public class MaterialDefinitionServiceTests_GetAll
{
    private readonly Mock<IKafkaProducer> _mockKafkaProducer;
    private readonly Mock<ILogger<Services.MaterialDefinitionService>> _mockLogger;

    public MaterialDefinitionServiceTests_GetAll()
    {
        _mockKafkaProducer = new Mock<IKafkaProducer>();
        _mockLogger = new Mock<ILogger<Services.MaterialDefinitionService>>();
    }

    [Fact]
    public async Task GetAllAsync_WithDefaultParameters_ShouldReturnPagedResults()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var parameters = TestDataBuilder.CreateValidQueryParameters();

        // Act
        var result = await service.GetAllAsync(parameters);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(50, result.PageSize);
    }

    [Fact]
    public async Task GetAllAsync_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        
        var parameters = new Api.Contracts.Requests.QueryParameters
        {
            Page = 1,
            PageSize = 1,
            Sort = "name",
            Order = "asc"
        };

        // Act
        var result = await service.GetAllAsync(parameters);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public async Task GetAllAsync_WithSearchFilter_ShouldReturnMatchingResults()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        
        var parameters = new Api.Contracts.Requests.QueryParameters
        {
            Page = 1,
            PageSize = 50,
            Search = "material 1",
            Sort = "name",
            Order = "asc"
        };

        // Act
        var result = await service.GetAllAsync(parameters);

        // Assert
        Assert.Single(result.Items);
        Assert.Contains("001", result.Items[0].Name);
    }

    [Fact]
    public async Task GetAllAsync_WithSortByName_ShouldReturnSortedResults()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        
        var parameters = new Api.Contracts.Requests.QueryParameters
        {
            Page = 1,
            PageSize = 50,
            Sort = "name",
            Order = "asc"
        };

        // Act
        var result = await service.GetAllAsync(parameters);

        // Assert
        Assert.Equal("TestMaterial001", result.Items[0].Name);
        Assert.Equal("TestMaterial002", result.Items[1].Name);
    }

    [Fact]
    public async Task GetAllAsync_WithDescendingOrder_ShouldReturnReversedResults()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(context);
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        
        var parameters = new Api.Contracts.Requests.QueryParameters
        {
            Page = 1,
            PageSize = 50,
            Sort = "name",
            Order = "desc"
        };

        // Act
        var result = await service.GetAllAsync(parameters);

        // Assert
        Assert.Equal("TestMaterial002", result.Items[0].Name);
        Assert.Equal("TestMaterial001", result.Items[1].Name);
    }

    [Fact]
    public async Task GetAllAsync_WithNoResults_ShouldReturnEmptyList()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new Services.MaterialDefinitionService(context, _mockKafkaProducer.Object, _mockLogger.Object);
        var parameters = TestDataBuilder.CreateValidQueryParameters();

        // Act
        var result = await service.GetAllAsync(parameters);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }
}
