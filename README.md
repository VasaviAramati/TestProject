# MaterialDefinition Microservice

> **A production-ready .NET 10.0 microservice for managing industrial material definitions with event streaming and RESTful API.**

[![.NET Version](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
- [API Documentation](#api-documentation)
- [Configuration](#configuration)
- [Docker Deployment](#docker-deployment)
- [Testing](#testing)
- [Project Structure](#project-structure)
- [Contributing](#contributing)

---

## Overview

The **MaterialDefinition Microservice** is a comprehensive solution for managing industrial material definitions with complete CRUD operations, event-driven architecture using Apache Kafka, and robust security with JWT authentication.

### Key Capabilities

- ✅ Full CRUD operations for material definitions
- ✅ Bulk creation support (multiple items in single request)
- ✅ Event streaming with Apache Kafka
- ✅ JWT-based authentication and authorization
- ✅ PostgreSQL database with EF Core
- ✅ Comprehensive unit tests with xUnit
- ✅ Docker containerization
- ✅ Health checks for monitoring
- ✅ Structured logging with Serilog
- ✅ API versioning (/v1)
- ✅ Swagger/OpenAPI documentation

---

## Features

### Core Functionality

- **Create**: Add one or multiple material definitions in a single atomic transaction
- **Read**: Retrieve material definitions with pagination, filtering, and sorting
- **Update**: Modify existing material definitions
- **Delete**: Remove material definitions with event publishing
- **Search**: Full-text search across name, description, and JSON properties

### Business Rules

- Unique material definition names (enforced at database and application level)
- Audit tracking (created/updated timestamps and users)
- Flexible JSON properties for extensibility
- Serialized/unserialized material classification

### Non-Functional Features

- Response time < 200ms for single operations
- Support for 1000+ concurrent users
- Horizontal scalability
- 99.9% uptime target
- Graceful degradation (Kafka failures don't block operations)

---

## Architecture

### Layered Architecture

```
┌─────────────────────────────────────────────┐
│           API Layer (Endpoints)              │
│  - MaterialDefinitionsEndpoints              │
│  - AuthenticationEndpoints                   │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│      Application Layer (Interfaces)          │
│  - IMaterialDefinitionService                │
│  - IKafkaProducer                            │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│       Domain Layer (Entities)                │
│  - MaterialDefinition                        │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│    Infrastructure Layer (Persistence)        │
│  - MaterialDefinitionDbContext               │
│  - KafkaProducer                             │
└─────────────────────────────────────────────┘
```

### External Dependencies

- **PostgreSQL 16**: Primary data store
- **Apache Kafka 3.5+**: Event streaming
- **Zookeeper**: Kafka coordination

---

## Technology Stack

| Component        | Technology            | Version |
| ---------------- | --------------------- | ------- |
| Runtime          | .NET                  | 10.0    |
| API Framework    | ASP.NET Core          | 10.0    |
| Database         | PostgreSQL            | 16+     |
| ORM              | Entity Framework Core | 10.0    |
| Message Broker   | Apache Kafka          | 3.5+    |
| Logging          | Serilog               | 8.0+    |
| Authentication   | JWT Bearer            | -       |
| Testing          | xUnit                 | 2.9+    |
| Containerization | Docker                | 24+     |

---

## Getting Started

### Prerequisites

- .NET 10.0 SDK
- Docker Desktop (for infrastructure)
- PostgreSQL 16+ (or use Docker)
- Apache Kafka 3.5+ (or use Docker)

### Required NuGet Packages

The solution uses the following key packages:
- **Npgsql.EntityFrameworkCore.PostgreSQL** 10.0.0 - PostgreSQL provider
- **AspNetCore.HealthChecks.NpgSql** 8.0.2 - PostgreSQL health checks
- **Microsoft.AspNetCore.Authentication.JwtBearer** 10.0.0 - JWT authentication
- **Confluent.Kafka** 2.3.0 - Kafka client
- **Serilog.AspNetCore** 8.0.3 - Structured logging
- **Swashbuckle.AspNetCore** 7.2.0 - OpenAPI/Swagger documentation

### Quick Start

**1. Clone the repository**

```bash
cd c:\Repositories\pfao_material_service
```

**2. Start infrastructure services**

```powershell
cd build
docker-compose up -d
```

This starts PostgreSQL, Kafka, and Zookeeper.

**3. Restore dependencies**

```powershell
cd ..
dotnet restore
```

**4. Apply database migrations**

```powershell
dotnet ef database update --project src/MaterialDefinitionService
```

**5. Run the application**

```powershell
dotnet run --project src/MaterialDefinitionService
```

The API will be available at `http://localhost:5001`

**6. Access Swagger UI**

Open your browser and navigate to: `http://localhost:5001`

---

## API Documentation

### Base URL

- Development: `http://localhost:5001/v1`
- Production: `https://api.example.com/v1`

### Authentication

All endpoints (except `/health` and `/v1/auth/token`) require JWT authentication.

**Get a token:**

```http
POST /v1/auth/token
Content-Type: application/json

{
  "username": "user@example.com",
  "password": "password"
}
```

**Use the token:**

```http
Authorization: Bearer <your-token>
```

### Endpoints

#### Create Material Definitions (Bulk)

```http
POST /v1/materialdefinitions
Authorization: Bearer <token>
Content-Type: application/json

[
  {
    "name": "MatDef001",
    "description": "Material Definition 001",
    "isSerialized": true,
    "materialDefinitionProperties": {
      "manufacturer": "TestCo",
      "model": "ABC123"
    }
  }
]
```

#### Get All Material Definitions

```http
GET /v1/materialdefinitions?page=1&pageSize=50&search=test&sort=name&order=asc
Authorization: Bearer <token>
```

#### Get Material Definition by Name

```http
GET /v1/materialdefinitions/{name}
Authorization: Bearer <token>
```

#### Update Material Definition

```http
PUT /v1/materialdefinitions/{name}
Authorization: Bearer <token>
Content-Type: application/json

{
  "description": "Updated description",
  "isSerialized": false,
  "materialDefinitionProperties": {
    "updated": true
  }
}
```

#### Delete Material Definition

```http
DELETE /v1/materialdefinitions/{name}
Authorization: Bearer <token>
```

### Health Checks

```http
GET /health
GET /health/ready
GET /health/live
```

---

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=materialdefinition_db;Username=postgres;Password=postgres"
  },
  "JwtSettings": {
    "Issuer": "materialdefinition-service",
    "Audience": "materialdefinition-api",
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong",
    "ExpirationMinutes": 60
  },
  "KafkaSettings": {
    "Enabled": true,
    "BootstrapServers": "localhost:9092",
    "Topic": "pfao.materialdefinition"
  }
}
```

### Environment Variables

Override configuration using environment variables:

```bash
ConnectionStrings__DefaultConnection="Host=db;Port=5432;..."
JwtSettings__Key="production-secret-key"
KafkaSettings__Enabled="true"
KafkaSettings__BootstrapServers="kafka:29092"
```

---

## Docker Deployment

### Build Docker Image

```powershell
docker build -t materialdefinition-service:1.0.0 -f src/MaterialDefinitionService/Dockerfile .
```

### Run with Docker Compose

```powershell
cd build
docker-compose up -d
```

This starts all required services:
- PostgreSQL (port 5432)
- Zookeeper (port 2181)
- Kafka (port 9092)

### Docker Compose Services

```yaml
services:
  postgres:    # PostgreSQL database
  zookeeper:   # Kafka coordinator
  kafka:       # Message broker
```

---

## Testing

### Run Unit Tests

```powershell
dotnet test tests/MaterialDefinitionService.UnitTests
```

### Run with Coverage

```powershell
dotnet test tests/MaterialDefinitionService.UnitTests /p:CollectCoverage=true
```

### Test Structure

```
tests/MaterialDefinitionService.UnitTests/
├── Services/
│   ├── MaterialDefinitionServiceTests_Create.cs
│   ├── MaterialDefinitionServiceTests_Update.cs
│   ├── MaterialDefinitionServiceTests_Delete.cs
│   ├── MaterialDefinitionServiceTests_GetAll.cs
│   └── MaterialDefinitionServiceTests_GetByName.cs
└── Helpers/
    ├── TestDataBuilder.cs
    └── TestDbContextFactory.cs
```

---

## Project Structure

```
MaterialDefinitionService/
├── src/
│   └── MaterialDefinitionService/
│       ├── Api/                       # API endpoints and contracts
│       │   ├── Endpoints/
│       │   └── Contracts/
│       ├── Domain/                    # Domain entities
│       │   └── Entities/
│       ├── Application/               # Application interfaces
│       │   └── Interfaces/
│       ├── Infrastructure/            # Infrastructure implementations
│       │   ├── Persistence/EfCore/
│       │   └── Messaging/
│       ├── Services/                  # Business logic
│       ├── Middleware/                # Custom middleware
│       ├── Extensions/                # DI extensions
│       ├── Options/                   # Configuration classes
│       ├── Health/                    # Health checks
│       └── Program.cs                 # Application entry point
├── tests/
│   └── MaterialDefinitionService.UnitTests/
├── build/
│   └── docker-compose.yml
├── docs/
│   └── MaterialDefinition_MICROSERVICE_REQUIREMENTS.md
├── MaterialDefinitionService.sln
└── README.md
```

---

## Development Commands

### Database Migrations

```powershell
# Add migration
dotnet ef migrations add MigrationName --project src/MaterialDefinitionService

# Update database
dotnet ef database update --project src/MaterialDefinitionService

# Remove last migration
dotnet ef migrations remove --project src/MaterialDefinitionService
```

### Build and Run

```powershell
# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Run application
dotnet run --project src/MaterialDefinitionService

# Build for production
dotnet publish -c Release -o ./publish
```

---

## Event Streaming

### Kafka Events

The service publishes events for all state changes:

**Event Types:**
- `MaterialDefinition.created`
- `MaterialDefinition.updated`
- `MaterialDefinition.deleted`

**Event Structure:**

```json
{
  "eventId": "guid",
  "eventType": "MaterialDefinition.created",
  "materialDefinitionName": "MatDef001",
  "timestamp": "2025-12-18T10:00:00Z",
  "user": "user@example.com",
  "payload": {
    "name": "MatDef001",
    "description": "...",
    ...
  }
}
```

### Disable Kafka (Development)

Set in `appsettings.Development.json`:

```json
{
  "KafkaSettings": {
    "Enabled": false
  }
}
```

---

## Monitoring

### Health Endpoints

- `/health` - Overall health status
- `/health/ready` - Readiness probe (DB + Kafka)
- `/health/live` - Liveness probe

### Logging

Logs are written to:
- Console (structured JSON)
- File: `logs/materialdefinition-service-{Date}.log`

---

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

## License

This project is licensed under the MIT License.

---

## Support

For issues, questions, or contributions, please open an issue in the repository.

---

## Version History

See [CHANGELOG.md](CHANGELOG.md) for detailed version history.

**Current Version:** 1.0.0
