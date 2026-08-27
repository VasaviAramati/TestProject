# Quick Start Guide - MaterialDefinition Microservice

> **Built with .NET 10.0**

This guide will get you up and running in under 5 minutes.

## 🚀 Quick Start (3 Steps)

### Step 1: Start Infrastructure
```powershell
cd c:\Repositories\pfao_material_service\build
docker-compose up -d
```
Wait ~30 seconds for PostgreSQL and Kafka to start.

### Step 2: Run the Application
```powershell
cd c:\Repositories\pfao_material_service
dotnet run --project src\MaterialDefinitionService
```

### Step 3: Open Swagger UI
Open browser: **http://localhost:5001**

---

## 🔑 Get Your First JWT Token

1. In Swagger UI, expand **POST /v1/auth/token**
2. Click **"Try it out"**
3. Use this request body:
```json
{
  "username": "admin@example.com",
  "password": "password"
}
```
4. Click **"Execute"**
5. Copy the token from the response

---

## 🎯 Authorize Swagger

1. Click the **"Authorize"** button (🔓) at the top right
2. Enter: `Bearer <paste-your-token-here>`
3. Click **"Authorize"**
4. Click **"Close"**

Now all endpoints are unlocked! 🎉

---

## 📝 Create Your First Material Definition

1. Expand **POST /v1/materialdefinitions**
2. Click **"Try it out"**
3. Use this request body:
```json
[
  {
    "name": "PUMP-001",
    "description": "Centrifugal Pump Model A",
    "isSerialized": true,
    "materialDefinitionProperties": {
      "manufacturer": "Grundfos",
      "model": "CR 64",
      "flowRate": 100,
      "power": 15
    }
  }
]
```
4. Click **"Execute"**
5. See the response with Status **201 Created**

---

## 🔍 Query Material Definitions

1. Expand **GET /v1/materialdefinitions**
2. Click **"Try it out"**
3. Try these query parameters:
   - **page**: 1
   - **pageSize**: 10
   - **search**: PUMP
   - **sort**: name
   - **order**: asc
4. Click **"Execute"**

---

## 📊 Test Other Operations

### Get by Name
- **GET /v1/materialdefinitions/PUMP-001**

### Update
- **PUT /v1/materialdefinitions/PUMP-001**
```json
{
  "description": "Updated: Centrifugal Pump Model A - Serviced",
  "isSerialized": true,
  "materialDefinitionProperties": {
    "manufacturer": "Grundfos",
    "model": "CR 64",
    "lastService": "2025-12-18"
  }
}
```

### Delete
- **DELETE /v1/materialdefinitions/PUMP-001**

---

## ✅ Check Health

Open these URLs in your browser (no authentication needed):
- http://localhost:5001/health
- http://localhost:5001/health/ready
- http://localhost:5001/health/live

---

## 🧪 Run Tests

```powershell
cd c:\Repositories\pfao_material_service
dotnet test tests\MaterialDefinitionService.UnitTests
```

Expected: **All tests pass** ✅

---

## 📦 What's Running?

After `docker-compose up -d`, you have:
- **PostgreSQL** on port 5432
- **Kafka** on port 9092
- **Zookeeper** on port 2181

Check status:
```powershell
docker-compose ps
```

Stop everything:
```powershell
docker-compose down
```

---

## 📚 Sample Data

Try creating multiple items at once:

```json
[
  {
    "name": "COMP-001",
    "description": "Rotary Compressor",
    "isSerialized": true,
    "materialDefinitionProperties": {
      "type": "Rotary",
      "pressure": 10,
      "capacity": 500
    }
  },
  {
    "name": "VALVE-001",
    "description": "Control Valve DN50",
    "isSerialized": false,
    "materialDefinitionProperties": {
      "size": "DN50",
      "material": "Stainless Steel",
      "pressure": 16
    }
  },
  {
    "name": "MOTOR-001",
    "description": "Electric Motor 15kW",
    "isSerialized": true,
    "materialDefinitionProperties": {
      "power": 15,
      "voltage": 400,
      "rpm": 1500
    }
  }
]
```

---

## 🔧 Troubleshooting

### Database Connection Error
- Make sure Docker containers are running: `docker-compose ps`
- Wait 30 seconds after `docker-compose up -d`

### Port Already in Use
- PostgreSQL: Change port in docker-compose.yml (5432 → 5433)
- API: Change port in launchSettings.json (5001 → 5002)

### Kafka Disabled Warning
- This is normal in Development mode
- Events are logged but not published
- Enable in appsettings.Development.json if needed

---

## 🎯 Next Steps

1. ✅ Explore all API endpoints in Swagger
2. ✅ Review the README.md for detailed documentation
3. ✅ Check CHANGELOG.md for version history
4. ✅ Read PROJECT_SUMMARY.md for complete overview
5. ✅ Examine test files to understand the code
6. ✅ Try modifying the code and running tests

---

## 📞 Need Help?

- Review [README.md](README.md) for detailed documentation
- Check [PROJECT_SUMMARY.md](PROJECT_SUMMARY.md) for complete overview
- Read [docs/MaterialDefinition_MICROSERVICE_REQUIREMENTS.md](docs/MaterialDefinition_MICROSERVICE_REQUIREMENTS.md) for specifications

---

**Happy Coding! 🚀**
