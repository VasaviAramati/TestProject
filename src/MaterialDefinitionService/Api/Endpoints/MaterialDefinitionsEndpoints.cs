using MaterialDefinitionService.Api.Contracts.Requests;
using MaterialDefinitionService.Api.Contracts.Responses;
using MaterialDefinitionService.Application.Interfaces;
using MaterialDefinitionService.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MaterialDefinitionService.Api.Endpoints;

/// <summary>
/// Material Definition API endpoints
/// </summary>
public static class MaterialDefinitionsEndpoints
{
    public static void MapMaterialDefinitionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/materialdefinitions")
            .WithTags("MaterialDefinitions")
            .RequireAuthorization();

        // Create MaterialDefinitions (bulk)
        group.MapPost("/", CreateMaterialDefinitionsAsync)
            .Produces<ApiResponse<List<MaterialDefinitionResponse>>>(StatusCodes.Status201Created)
            .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest)
            .Produces<ApiResponse<object>>(StatusCodes.Status409Conflict)
            .WithName("CreateMaterialDefinitions");

        // Update MaterialDefinition
        group.MapPut("/{name}", UpdateMaterialDefinitionAsync)
            .Produces<ApiResponse<MaterialDefinitionResponse>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound)
            .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest)
            .WithName("UpdateMaterialDefinition");

        // Delete MaterialDefinition
        group.MapDelete("/{name}", DeleteMaterialDefinitionAsync)
            .Produces<ApiResponse<object>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound)
            .WithName("DeleteMaterialDefinition");

        // Get all MaterialDefinitions (paginated)
        group.MapGet("/", GetAllMaterialDefinitionsAsync)
            .Produces<ApiResponse<PagedResponse<MaterialDefinitionResponse>>>(StatusCodes.Status200OK)
            .WithName("GetAllMaterialDefinitions");

        // Get MaterialDefinition by name
        group.MapGet("/{name}", GetMaterialDefinitionByNameAsync)
            .Produces<ApiResponse<MaterialDefinitionResponse>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound)
            .WithName("GetMaterialDefinitionByName");
    }

    private static async Task<IResult> CreateMaterialDefinitionsAsync(
        [FromBody] List<MaterialDefinitionRequest> requests,
        [FromServices] IMaterialDefinitionService service,
        ClaimsPrincipal user)
    {
        if (requests == null || requests.Count == 0)
        {
            return Results.BadRequest(ApiResponse<object>.Error(
                "Request body cannot be empty",
                "VALIDATION_ERROR"));
        }

        var userId = user.FindFirst(ClaimTypes.Email)?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
        var entities = await service.CreateAsync(requests, userId);

        var responses = entities.Select(e => new MaterialDefinitionResponse
        {
            Name = e.Name,
            Description = e.Description,
            IsSerialized = e.IsSerialized,
            MaterialDefinitionProperties = e.GetPropertiesAsDictionary(),
            CreatedOn = e.CreatedOn,
            CreatedBy = e.CreatedBy,
            UpdatedOn = e.UpdatedOn,
            UpdatedBy = e.UpdatedBy
        }).ToList();

        return Results.Created(
            $"/v1/materialdefinitions",
            ApiResponse<List<MaterialDefinitionResponse>>.Success(
                responses,
                $"{responses.Count} material definition(s) created successfully"));
    }

    private static async Task<IResult> UpdateMaterialDefinitionAsync(
        string name,
        [FromBody] UpdateMaterialDefinitionRequest request,
        [FromServices] IMaterialDefinitionService service,
        ClaimsPrincipal user)
    {
        var userId = user.FindFirst(ClaimTypes.Email)?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
        var entity = await service.UpdateAsync(name, request, userId);

        var response = new MaterialDefinitionResponse
        {
            Name = entity.Name,
            Description = entity.Description,
            IsSerialized = entity.IsSerialized,
            MaterialDefinitionProperties = entity.GetPropertiesAsDictionary(),
            CreatedOn = entity.CreatedOn,
            CreatedBy = entity.CreatedBy,
            UpdatedOn = entity.UpdatedOn,
            UpdatedBy = entity.UpdatedBy
        };

        return Results.Ok(ApiResponse<MaterialDefinitionResponse>.Success(
            response,
            "Material definition updated successfully"));
    }

    private static async Task<IResult> DeleteMaterialDefinitionAsync(
        string name,
        [FromServices] IMaterialDefinitionService service,
        ClaimsPrincipal user)
    {
        var userId = user.FindFirst(ClaimTypes.Email)?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
        await service.DeleteAsync(name, userId);

        return Results.Ok(ApiResponse<object>.Success(
            null,
            "Material definition deleted successfully"));
    }

    private static async Task<IResult> GetAllMaterialDefinitionsAsync(
        [AsParameters] QueryParameters parameters,
        [FromServices] IMaterialDefinitionService service)
    {
        var result = await service.GetAllAsync(parameters);

        return Results.Ok(ApiResponse<PagedResponse<MaterialDefinitionResponse>>.Success(
            result,
            "Material definitions retrieved successfully"));
    }

    private static async Task<IResult> GetMaterialDefinitionByNameAsync(
        string name,
        [FromServices] IMaterialDefinitionService service)
    {
        var entity = await service.GetByNameAsync(name);
        
        if (entity == null)
        {
            return Results.NotFound(ApiResponse<object>.Error(
                $"Material definition not found: {name}",
                "NOT_FOUND"));
        }

        var response = new MaterialDefinitionResponse
        {
            Name = entity.Name,
            Description = entity.Description,
            IsSerialized = entity.IsSerialized,
            MaterialDefinitionProperties = entity.GetPropertiesAsDictionary(),
            CreatedOn = entity.CreatedOn,
            CreatedBy = entity.CreatedBy,
            UpdatedOn = entity.UpdatedOn,
            UpdatedBy = entity.UpdatedBy
        };

        return Results.Ok(ApiResponse<MaterialDefinitionResponse>.Success(
            response,
            "Material definition retrieved successfully"));
    }
}
