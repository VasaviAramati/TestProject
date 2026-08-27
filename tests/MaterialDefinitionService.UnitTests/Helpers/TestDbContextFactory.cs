using MaterialDefinitionService.Domain.Entities;
using MaterialDefinitionService.Infrastructure.Persistence.EfCore;
using Microsoft.EntityFrameworkCore;

namespace MaterialDefinitionService.UnitTests.Helpers;

/// <summary>
/// Factory for creating in-memory database contexts for testing
/// </summary>
public static class TestDbContextFactory
{
    /// <summary>
    /// Creates a new in-memory database context
    /// </summary>
    public static MaterialDefinitionDbContext Create()
    {
        var options = new DbContextOptionsBuilder<MaterialDefinitionDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new MaterialDefinitionDbContext(options);
        context.Database.EnsureCreated();

        return context;
    }

    /// <summary>
    /// Seeds the database with test data
    /// </summary>
    public static void SeedTestData(MaterialDefinitionDbContext context)
    {
        var materialDefinitions = new List<MaterialDefinition>
        {
            new MaterialDefinition
            {
                Name = "TestMaterial001",
                Description = "Test material 1",
                IsSerialized = true,
                MaterialDefinitionProperties = "{\"manufacturer\":\"TestCo\",\"model\":\"ABC123\"}",
                CreatedOn = DateTime.UtcNow.AddDays(-10),
                CreatedBy = "test@example.com",
                UpdatedOn = DateTime.UtcNow.AddDays(-10),
                UpdatedBy = "test@example.com"
            },
            new MaterialDefinition
            {
                Name = "TestMaterial002",
                Description = "Test material 2",
                IsSerialized = false,
                MaterialDefinitionProperties = "{\"type\":\"Component\"}",
                CreatedOn = DateTime.UtcNow.AddDays(-5),
                CreatedBy = "test@example.com",
                UpdatedOn = DateTime.UtcNow.AddDays(-5),
                UpdatedBy = "test@example.com"
            }
        };

        context.MaterialDefinitions.AddRange(materialDefinitions);
        context.SaveChanges();
    }
}
