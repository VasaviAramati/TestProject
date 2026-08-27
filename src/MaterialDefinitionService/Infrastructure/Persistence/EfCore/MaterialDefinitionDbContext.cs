using MaterialDefinitionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaterialDefinitionService.Infrastructure.Persistence.EfCore;

/// <summary>
/// Database context for MaterialDefinition service
/// </summary>
public class MaterialDefinitionDbContext : DbContext
{
    public MaterialDefinitionDbContext(DbContextOptions<MaterialDefinitionDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// MaterialDefinitions table
    /// </summary>
    public DbSet<MaterialDefinition> MaterialDefinitions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure MaterialDefinition entity
        modelBuilder.Entity<MaterialDefinition>(entity =>
        {
            // Table name
            entity.ToTable("material_definitions");

            // Primary key
            entity.HasKey(e => e.Name);

            // Property configurations
            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.Description)
                .HasColumnName("description")
                .HasMaxLength(1000);

            entity.Property(e => e.IsSerialized)
                .HasColumnName("is_serialized")
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.MaterialDefinitionProperties)
                .HasColumnName("material_definition_properties")
                .HasColumnType("jsonb");

            entity.Property(e => e.CreatedOn)
                .HasColumnName("created_on")
                .IsRequired()
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.CreatedBy)
                .HasColumnName("created_by")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.UpdatedOn)
                .HasColumnName("updated_on")
                .IsRequired()
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.UpdatedBy)
                .HasColumnName("updated_by")
                .HasMaxLength(200)
                .IsRequired();

            // Indexes
            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("ix_material_definitions_name");

            entity.HasIndex(e => e.CreatedOn)
                .HasDatabaseName("ix_material_definitions_created_on");
        });
    }
}
