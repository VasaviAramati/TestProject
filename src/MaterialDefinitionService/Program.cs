using MaterialDefinitionService.Api.Endpoints;
using MaterialDefinitionService.Extensions;
using MaterialDefinitionService.Infrastructure.Persistence.EfCore;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

try
{
    Log.Information("Starting MaterialDefinition Service");

    // Add services to the container
    builder.Services.AddDatabaseContext(builder.Configuration);
    builder.Services.AddJwtAuthentication(builder.Configuration);
    builder.Services.AddKafkaMessaging(builder.Configuration);
    builder.Services.AddApplicationServices();
    builder.Services.AddHealthChecks(builder.Configuration);
    builder.Services.AddSwaggerDocumentation();

    // Add CORS
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    // Add response compression
    builder.Services.AddResponseCompression(options =>
    {
        options.EnableForHttps = true;
    });

    var app = builder.Build();

    // Apply database migrations
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<MaterialDefinitionDbContext>();
        try
        {
            Log.Information("Applying database migrations");
            dbContext.Database.Migrate();
            Log.Information("Database migrations applied successfully");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error applying database migrations");
        }
    }

    // Configure the HTTP request pipeline
    app.UseCustomMiddleware();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "MaterialDefinition Service API v1");
            options.RoutePrefix = string.Empty; // Set Swagger UI at app root
        });
    }

    app.UseCors();
    app.UseResponseCompression();

    app.UseAuthentication();
    app.UseAuthorization();

    // Map health check endpoints
    app.MapHealthChecks("/health").AllowAnonymous();
    app.MapHealthChecks("/health/ready").AllowAnonymous();
    app.MapHealthChecks("/health/live").AllowAnonymous();

    // Map API endpoints
    app.MapAuthenticationEndpoints();
    app.MapMaterialDefinitionEndpoints();

    app.Run();

    Log.Information("MaterialDefinition Service stopped cleanly");
}
catch (Exception ex)
{
    Log.Fatal(ex, "MaterialDefinition Service terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
