using MaterialDefinitionService.Api.Contracts.Requests;
using MaterialDefinitionService.Api.Contracts.Responses;
using MaterialDefinitionService.Domain.Entities;

namespace MaterialDefinitionService.Application.Interfaces;

/// <summary>
/// Service interface for MaterialDefinition operations
/// </summary>
public interface IMaterialDefinitionService
{
    /// <summary>
    /// Creates one or more material definitions in a bulk operation
    /// </summary>
    /// <param name="requests">List of material definition requests</param>
    /// <param name="userId">User email from JWT token</param>
    /// <returns>List of created material definitions</returns>
    Task<List<MaterialDefinition>> CreateAsync(List<MaterialDefinitionRequest> requests, string userId);

    /// <summary>
    /// Updates an existing material definition
    /// </summary>
    /// <param name="name">Material definition name</param>
    /// <param name="request">Update request</param>
    /// <param name="userId">User email from JWT token</param>
    /// <returns>Updated material definition</returns>
    Task<MaterialDefinition> UpdateAsync(string name, UpdateMaterialDefinitionRequest request, string userId);

    /// <summary>
    /// Deletes a material definition by name
    /// </summary>
    /// <param name="name">Material definition name</param>
    /// <param name="userId">User email from JWT token</param>
    Task DeleteAsync(string name, string userId);

    /// <summary>
    /// Retrieves all material definitions with filtering, sorting, and pagination
    /// </summary>
    /// <param name="parameters">Query parameters</param>
    /// <returns>Paged response of material definitions</returns>
    Task<PagedResponse<MaterialDefinitionResponse>> GetAllAsync(QueryParameters parameters);

    /// <summary>
    /// Retrieves a material definition by name
    /// </summary>
    /// <param name="name">Material definition name</param>
    /// <returns>Material definition or null if not found</returns>
    Task<MaterialDefinition?> GetByNameAsync(string name);
}
