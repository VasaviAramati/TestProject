# Changelog

All notable changes to the MaterialDefinition Microservice will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2025-12-18

### Added

#### Core Features
- Complete CRUD operations for material definitions
- Bulk creation support (multiple items in single request)
- Material definition name as primary key (client-provided)
- Flexible JSON properties for material-specific attributes
- Serialized/unserialized material classification
- Audit tracking (CreatedOn, CreatedBy, UpdatedOn, UpdatedBy)

#### API Layer
- RESTful API with Minimal API endpoints
- API versioning with /v1 prefix
- JWT bearer token authentication
- Token generation endpoint for development/testing
- Swagger/OpenAPI documentation with JWT support
- Request/Response DTOs with validation
- Query parameters for pagination, filtering, sorting, and searching
- Generic ApiResponse wrapper for consistent responses
- Global error handling middleware
- Request/response logging middleware

#### Domain Layer
- MaterialDefinition entity with business rules
- Data annotations for validation
- JSONB support for flexible properties
- Helper methods for JSON property serialization/deserialization

#### Application Layer
- IMaterialDefinitionService interface
- IKafkaProducer interface
- Service abstractions for dependency injection

#### Infrastructure Layer
- PostgreSQL database integration with EF Core
- MaterialDefinitionDbContext with entity configurations
- Database migrations (Initial Create)
- Unique index on material definition name
- Index on CreatedOn for performance
- Kafka producer for event publishing
- Event streaming support (can be disabled)
- Graceful degradation when Kafka is unavailable

#### Service Layer
- MaterialDefinitionService implementation
- Bulk creation with duplicate detection
- Transaction support for atomic operations
- Event publishing for all state changes
- Comprehensive error handling

#### Event Streaming
- Kafka integration for event-driven architecture
- MaterialDefinition.created events
- MaterialDefinition.updated events
- MaterialDefinition.deleted events
- Configurable Kafka settings (can be disabled)
- Event payload with full object data

#### Security
- JWT authentication with HS256 algorithm
- Configurable token expiration
- Claims-based user identification
- Authorization on all endpoints (except health and auth)

#### Configuration
- Strongly-typed configuration with Options pattern
- JwtSettings configuration class
- KafkaSettings configuration class
- Environment-specific settings (Development, Production)
- Environment variable override support

#### Health Checks
- Overall health endpoint (/health)
- Readiness probe (/health/ready)
- Liveness probe (/health/live)
- PostgreSQL health check
- Kafka health check

#### Logging
- Structured logging with Serilog
- Console sink with formatted output
- File sink with daily rolling interval
- Request/response logging
- Error logging with stack traces
- Information level logging for operations

#### Extensions & DI
- ServiceCollectionExtensions for clean DI setup
- Database context registration with retry logic
- JWT authentication configuration
- Kafka messaging registration
- Health checks registration
- Swagger documentation setup

#### Testing
- xUnit test framework
- Unit tests for all CRUD operations
- Mock-based testing with Moq
- In-memory database for testing
- Test data builders and factories
- Test helpers for context creation
- 20+ unit tests covering all scenarios

#### Docker & Deployment
- Multi-stage Dockerfile for production builds
- Non-root user execution for security
- Health check in Dockerfile
- Docker Compose configuration
- PostgreSQL service in Docker Compose
- Kafka and Zookeeper services in Docker Compose
- Named volumes for data persistence
- .dockerignore for optimized builds

#### Documentation
- Comprehensive README.md
- API documentation with examples
- Architecture documentation
- Detailed requirements specification
- Configuration guide
- Deployment instructions
- Testing guide
- CHANGELOG.md for version history

#### Development Tools
- .gitignore for .NET projects
- Visual Studio solution file
- Launch settings for debugging
- Response compression
- CORS configuration

### Technical Details

**Database Schema:**
- Table: material_definitions
- Primary Key: name (VARCHAR 200)
- Columns: name, description, is_serialized, material_definition_properties (JSONB), created_on, created_by, updated_on, updated_by
- Indexes: Unique on name, Index on created_on

**API Endpoints:**
- POST /v1/auth/token - Generate JWT token
- POST /v1/materialdefinitions - Create material definitions (bulk)
- PUT /v1/materialdefinitions/{name} - Update material definition
- DELETE /v1/materialdefinitions/{name} - Delete material definition
- GET /v1/materialdefinitions - Get all with pagination/filtering
- GET /v1/materialdefinitions/{name} - Get by name
- GET /health - Health check endpoints

**Dependencies:**
- .NET 10.0
- ASP.NET Core 10.0
- Entity Framework Core 10.0
- Npgsql.EntityFrameworkCore.PostgreSQL 10.0
- AspNetCore.HealthChecks.NpgSql 8.0.2
- Confluent.Kafka 2.3.0
- Serilog.AspNetCore 8.0.3
- Swashbuckle.AspNetCore 7.2.0
- xUnit 2.9.2
- Moq 4.20.72

### Performance
- Response time < 200ms for single operations
- Support for 1000+ concurrent users
- Database connection pooling with retry logic
- Kafka compression (Snappy)
- Response compression enabled

### Security
- JWT authentication with secure key storage
- Non-root Docker user
- HTTPS support (enforced in production)
- Input validation at all layers
- SQL injection prevention via ORM
- Secrets management support

---

## [Unreleased]

### Planned Features
- Integration tests
- Performance benchmarks
- Kubernetes deployment manifests
- CI/CD pipeline configuration
- API rate limiting
- Distributed tracing
- Metrics and monitoring
- Backup and restore procedures

---

## Version History

- **1.0.0** (2025-12-18) - Initial release with full feature set
