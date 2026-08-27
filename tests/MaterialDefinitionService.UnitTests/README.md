# MaterialDefinition Service - Unit Tests

This directory contains unit tests for the MaterialDefinition Service.

## Test Framework

- **xUnit** 2.9.2 - Test framework
- **Moq** 4.20.72 - Mocking framework
- **EF Core InMemory** 9.0.0 - In-memory database for testing

## Test Structure

```
MaterialDefinitionService.UnitTests/
├── Basic/
│   └── SimpleTest.cs                          # Basic sanity tests
├── Services/
│   ├── MaterialDefinitionServiceTests_Create.cs    # Create operation tests
│   ├── MaterialDefinitionServiceTests_Update.cs    # Update operation tests
│   ├── MaterialDefinitionServiceTests_Delete.cs    # Delete operation tests
│   ├── MaterialDefinitionServiceTests_GetAll.cs    # Get all operation tests
│   └── MaterialDefinitionServiceTests_GetByName.cs # Get by name tests
└── Helpers/
    ├── TestDataBuilder.cs                     # Test data factory
    └── TestDbContextFactory.cs                # InMemory DbContext factory
```

## Running Tests

### Run all tests

```powershell
dotnet test
```

### Run with detailed output

```powershell
dotnet test --logger "console;verbosity=detailed"
```

### Run specific test class

```powershell
dotnet test --filter "FullyQualifiedName~MaterialDefinitionServiceTests_Create"
```

### Run with code coverage

```powershell
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## Test Categories

### Create Tests
- Valid single request
- Valid bulk request (multiple items)
- Duplicate names in request
- Duplicate names in database
- Audit field population
- Event publishing

### Update Tests
- Valid update request
- Non-existing material definition
- Audit field updates
- Null field handling
- Event publishing

### Delete Tests
- Existing material definition deletion
- Non-existing material definition
- Database removal verification
- Event publishing

### Get All Tests
- Default pagination
- Custom page sizes
- Search filtering
- Sorting (ascending/descending)
- Empty results

### Get By Name Tests
- Existing material definition
- Non-existing material definition
- Complete entity retrieval
- JSON properties handling

## Test Helpers

### TestDataBuilder
Creates valid test data for requests and queries.

```csharp
var request = TestDataBuilder.CreateValidMaterialDefinitionRequest();
var requests = TestDataBuilder.CreateValidMaterialDefinitionRequests(5);
var updateRequest = TestDataBuilder.CreateValidUpdateRequest();
var queryParams = TestDataBuilder.CreateValidQueryParameters();
```

### TestDbContextFactory
Creates in-memory database contexts for isolated testing.

```csharp
var context = TestDbContextFactory.Create();
TestDbContextFactory.SeedTestData(context); // Optional seeding
```

## Test Coverage Goals

- **Service Layer**: 100%
- **Overall**: 85%+

## Writing New Tests

1. Create test class in appropriate directory
2. Use descriptive test method names: `MethodName_Scenario_ExpectedResult`
3. Follow AAA pattern: Arrange, Act, Assert
4. Use test helpers for data creation
5. Mock external dependencies (Kafka, Logger)
6. Clean up resources in test disposal

## Example Test

```csharp
[Fact]
public async Task CreateAsync_WithValidRequest_ShouldCreateMaterialDefinition()
{
    // Arrange
    var context = TestDbContextFactory.Create();
    var service = new MaterialDefinitionService(context, mockKafka, mockLogger);
    var requests = TestDataBuilder.CreateValidMaterialDefinitionRequests(1);

    // Act
    var result = await service.CreateAsync(requests, "test@example.com");

    // Assert
    Assert.Single(result);
    Assert.Equal(requests[0].Name, result[0].Name);
}
```

## CI/CD Integration

Tests are designed to run in CI/CD pipelines with no external dependencies.
All tests use in-memory databases and mocked services.
