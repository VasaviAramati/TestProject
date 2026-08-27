using MaterialDefinitionService.Api.Contracts.Requests;
using MaterialDefinitionService.Api.Contracts.Responses;
using MaterialDefinitionService.Application.Interfaces;
using MaterialDefinitionService.Domain.Entities;
using MaterialDefinitionService.Infrastructure.Persistence.EfCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MaterialDefinitionService.Services;

/// <summary>
/// Service implementation for MaterialDefinition operations
/// </summary>
public class MaterialDefinitionService : IMaterialDefinitionService
{
    private readonly MaterialDefinitionDbContext _context;
    private readonly IKafkaProducer _kafkaProducer;
    private readonly ILogger<MaterialDefinitionService> _logger;

    public MaterialDefinitionService(
        MaterialDefinitionDbContext context,
        IKafkaProducer kafkaProducer,
        ILogger<MaterialDefinitionService> logger)
    {
        _context = context;
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    public async Task<List<MaterialDefinition>> CreateAsync(List<MaterialDefinitionRequest> requests, string userId)
    {
        _logger.LogInformation("Creating {Count} material definition(s)", requests.Count);

        // Check for duplicate names within the request
        var duplicatesInRequest = requests
            .GroupBy(r => r.Name.ToLower())
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicatesInRequest.Any())
        {
            throw new InvalidOperationException(
                $"Duplicate names in request: {string.Join(", ", duplicatesInRequest)}");
        }

        // Check for existing names in database
        var requestedNames = requests.Select(r => r.Name).ToList();
        var existingNames = await _context.MaterialDefinitions
            .Where(m => requestedNames.Contains(m.Name))
            .Select(m => m.Name)
            .ToListAsync();

        if (existingNames.Any())
        {
            throw new InvalidOperationException(
                $"Material definition(s) already exist: {string.Join(", ", existingNames)}");
        }

        // Create entities
        var entities = requests.Select(request => new MaterialDefinition
        {
            Name = request.Name,
            Description = request.Description,
            IsSerialized = request.IsSerialized,
            MaterialDefinitionProperties = request.MaterialDefinitionProperties != null
                ? JsonSerializer.Serialize(request.MaterialDefinitionProperties)
                : null,
            CreatedOn = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedOn = DateTime.UtcNow,
            UpdatedBy = userId
        }).ToList();

        // Add to database
        await _context.MaterialDefinitions.AddRangeAsync(entities);
        await _context.SaveChangesAsync();

        // Publish events
        foreach (var entity in entities)
        {
            await PublishEventAsync("MaterialDefinition.created", entity, userId);
        }

        _logger.LogInformation("Successfully created {Count} material definition(s)", entities.Count);
        return entities;
    }

    public async Task<MaterialDefinition> UpdateAsync(string name, UpdateMaterialDefinitionRequest request, string userId)
    {
        _logger.LogInformation("Updating material definition: {Name}", name);

        var entity = await _context.MaterialDefinitions.FindAsync(name);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Material definition not found: {name}");
        }

        // Update fields
        if (request.Description != null)
            entity.Description = request.Description;

        if (request.IsSerialized.HasValue)
            entity.IsSerialized = request.IsSerialized.Value;

        if (request.MaterialDefinitionProperties != null)
        {
            entity.MaterialDefinitionProperties = JsonSerializer.Serialize(request.MaterialDefinitionProperties);
        }

        entity.UpdatedOn = DateTime.UtcNow;
        entity.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        // Publish event
        await PublishEventAsync("MaterialDefinition.updated", entity, userId);

        _logger.LogInformation("Successfully updated material definition: {Name}", name);
        return entity;
    }

    public async Task DeleteAsync(string name, string userId)
    {
        _logger.LogInformation("Deleting material definition: {Name}", name);

        var entity = await _context.MaterialDefinitions.FindAsync(name);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Material definition not found: {name}");
        }

        _context.MaterialDefinitions.Remove(entity);
        await _context.SaveChangesAsync();

        // Publish deletion event
        await PublishEventAsync("MaterialDefinition.deleted", entity, userId, isDeleted: true);

        _logger.LogInformation("Successfully deleted material definition: {Name}", name);
    }

    public async Task<PagedResponse<MaterialDefinitionResponse>> GetAllAsync(QueryParameters parameters)
    {
        _logger.LogInformation("Retrieving material definitions with parameters: {@Parameters}", parameters);

        var query = _context.MaterialDefinitions.AsQueryable();

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var searchLower = parameters.Search.ToLower();
            query = query.Where(m =>
                m.Name.ToLower().Contains(searchLower) ||
                (m.Description != null && m.Description.ToLower().Contains(searchLower)) ||
                (m.MaterialDefinitionProperties != null && m.MaterialDefinitionProperties.ToLower().Contains(searchLower)));
        }

        // Get total count
        var totalCount = await query.CountAsync();

        // Apply sorting
        query = parameters.Sort.ToLower() switch
        {
            "createdon" => parameters.Order.ToLower() == "desc"
                ? query.OrderByDescending(m => m.CreatedOn)
                : query.OrderBy(m => m.CreatedOn),
            _ => parameters.Order.ToLower() == "desc"
                ? query.OrderByDescending(m => m.Name)
                : query.OrderBy(m => m.Name)
        };

        // Apply pagination
        var items = await query
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        // Map to response
        var responseItems = items.Select(MapToResponse).ToList();

        return new PagedResponse<MaterialDefinitionResponse>
        {
            Items = responseItems,
            TotalCount = totalCount,
            PageNumber = parameters.Page,
            PageSize = parameters.PageSize
        };
    }

    public async Task<MaterialDefinition?> GetByNameAsync(string name)
    {
        _logger.LogInformation("Retrieving material definition by name: {Name}", name);
        return await _context.MaterialDefinitions.FindAsync(name);
    }

    private MaterialDefinitionResponse MapToResponse(MaterialDefinition entity)
    {
        return new MaterialDefinitionResponse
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
    }

    private async Task PublishEventAsync(string eventType, MaterialDefinition entity, string userId, bool isDeleted = false)
    {
        var eventPayload = isDeleted
            ? new { deletedOn = DateTime.UtcNow, deletedBy = userId }
            : (object)MapToResponse(entity);

        var materialEvent = new MaterialDefinitionEvent
        {
            EventId = Guid.NewGuid().ToString(),
            EventType = eventType,
            MaterialDefinitionName = entity.Name,
            Timestamp = DateTime.UtcNow,
            User = userId,
            Payload = eventPayload
        };

        await _kafkaProducer.PublishAsync(materialEvent);
    }
}
