using MaterialDefinitionService.Api.Contracts.Requests;

namespace MaterialDefinitionService.UnitTests.Helpers;

/// <summary>
/// Builder for creating test data
/// </summary>
public static class TestDataBuilder
{
    /// <summary>
    /// Creates a valid MaterialDefinitionRequest
    /// </summary>
    public static MaterialDefinitionRequest CreateValidMaterialDefinitionRequest(string? name = null)
    {
        return new MaterialDefinitionRequest
        {
            Name = name ?? $"TestMaterial{Guid.NewGuid().ToString()[..8]}",
            Description = "Test material description",
            IsSerialized = true,
            MaterialDefinitionProperties = new Dictionary<string, object>
            {
                { "manufacturer", "TestManufacturer" },
                { "model", "TestModel" },
                { "year", 2024 }
            }
        };
    }

    /// <summary>
    /// Creates a list of valid MaterialDefinitionRequest objects
    /// </summary>
    public static List<MaterialDefinitionRequest> CreateValidMaterialDefinitionRequests(int count)
    {
        var requests = new List<MaterialDefinitionRequest>();
        for (int i = 0; i < count; i++)
        {
            requests.Add(CreateValidMaterialDefinitionRequest($"TestMaterial{i:D3}"));
        }
        return requests;
    }

    /// <summary>
    /// Creates a valid UpdateMaterialDefinitionRequest
    /// </summary>
    public static UpdateMaterialDefinitionRequest CreateValidUpdateRequest()
    {
        return new UpdateMaterialDefinitionRequest
        {
            Description = "Updated description",
            IsSerialized = false,
            MaterialDefinitionProperties = new Dictionary<string, object>
            {
                { "updated", true },
                { "timestamp", DateTime.UtcNow.ToString() }
            }
        };
    }

    /// <summary>
    /// Creates valid QueryParameters
    /// </summary>
    public static QueryParameters CreateValidQueryParameters()
    {
        return new QueryParameters
        {
            Page = 1,
            PageSize = 50,
            Sort = "name",
            Order = "asc"
        };
    }
}
