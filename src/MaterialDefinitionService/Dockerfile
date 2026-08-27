# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["src/MaterialDefinitionService/MaterialDefinitionService.csproj", "src/MaterialDefinitionService/"]
RUN dotnet restore "src/MaterialDefinitionService/MaterialDefinitionService.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/MaterialDefinitionService"
RUN dotnet build "MaterialDefinitionService.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "MaterialDefinitionService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

# Create non-root user
RUN addgroup --system --gid 1000 appuser && \
    adduser --system --uid 1000 --ingroup appuser appuser

# Copy published files
COPY --from=publish /app/publish .

# Change ownership
RUN chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "MaterialDefinitionService.dll"]
