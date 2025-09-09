# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a comprehensive multitenant .NET 8 WebAPI that routes database operations to different MongoDB instances based on multiple tenant identification strategies. The architecture provides complete tenant isolation at the database level with production-ready features.

## Architecture

**Multitenant Strategy**: Database-per-tenant with multiple resolution strategies
- .NET 8 WebAPI application with advanced tenant routing
- MongoDB database instances per tenant (via Docker Compose)
- Multiple tenant identification methods: HTTP headers, JWT claims, subdomains, query parameters
- Global exception handling and comprehensive health checks

**Key Components**:
- `TenantResolutionMiddleware`: Handles multiple tenant identification strategies
- `MongoDbConnectionFactory`: Manages tenant-specific database connections with pooling
- `MongoRepository<T>`: Generic repository pattern for CRUD operations
- `TenantHealthCheck`: Monitors database connectivity per tenant
- `GlobalExceptionMiddleware`: Centralized error handling

**Infrastructure**:
- Tenant 1: MongoDB on port 27018 (tenant1:secret1)
- Tenant 2: MongoDB on port 27019 (tenant2:secret2)
- Each tenant has isolated data volumes and connection pooling

## Development Commands

### Build & Run (.NET 8 required)
- Build project: `dotnet build` (in MultiTenantApi folder)
- Run development: `dotnet run` (in MultiTenantApi folder)
- Watch mode: `dotnet watch run` (in MultiTenantApi folder)
- Test: `dotnet test` (when tests are added)

### Docker Operations
- Start databases only: `docker-compose up -d`
- Start full stack: `docker-compose -f docker-compose.full.yml up -d`
- Stop services: `docker-compose down`
- Reset all data: `docker-compose down -v && docker-compose up -d`
- View logs: `docker-compose logs -f [service_name]`

### Development Workflow
- Restore packages: `dotnet restore`
- Clean build: `dotnet clean`
- Publish: `dotnet publish`
- Build Docker image: `docker build -t multitenant-api ./MultiTenantApi`

## API Endpoints Structure

**Core Management**:
- `GET /liveness` - Kubernetes liveness probe
- `GET /readiness` - Kubernetes readiness probe

**Example Entity (Documents)**:
- `GET /api/documents` - List with pagination
- `GET /api/documents/{id}` - Get by ID
- `POST /api/documents` - Create new
- `PUT /api/documents/{id}` - Update existing
- `DELETE /api/documents/{id}` - Delete
- `GET /api/documents/search?name=query` - Search functionality
- `GET /api/documents/count` - Count documents

## Tenant Resolution Strategies

**Priority Order**:
1. **HTTP Header** (Primary): `tenantId: tenant1`
2. **JWT Claims**: Bearer token with `tenantId` or `tenant` claim
3. **Subdomain**: `tenant1.localhost` or `tenant1.yourdomain.com`
4. **Query Parameter**: `?tenant=tenant1`

**Configuration in appsettings.json**:
```json
{
  "TenantSettings": {
    "RequireTenantHeader": true,
    "TenantHeaderName": "tenantId",
    "DefaultTenant": "tenant1",
    "Tenants": {
      "tenant1": {
        "TenantId": "tenant1",
        "Name": "Tenant One",
        "ConnectionString": "mongodb://tenant1:secret1@localhost:27018",
        "DatabaseName": "tenant1_db",
        "IsActive": true
      }
    }
  }
}
```

## Key Implementation Patterns

**Tenant Context Management**: Scoped service maintains tenant throughout request lifecycle
**Connection Pooling**: Cached MongoDB clients per tenant for performance
**Generic Repository**: `IRepository<T>` with full CRUD operations (Find, List, Insert, Update, Delete)
**Error Handling**: Global middleware with MongoDB-specific error translation
**Health Monitoring**: Per-tenant database connectivity checks
**Logging**: Structured logging with tenant context in all operations

## Adding New Features

**New Tenant**:
1. Add tenant config to `appsettings.json`
2. Add MongoDB container to `docker-compose.yml`
3. Restart services

**New Entity Type**:
1. Create model in `Models/` folder with MongoDB attributes
2. Create controller inheriting from `ControllerBase`
3. Inject `IRepository<YourEntity>` and `ITenantService`
4. Use repository methods for CRUD operations

**Custom Business Logic**:
1. Create service interface in `Services/`
2. Implement service with tenant-aware operations
3. Register in `Program.cs` DI container
4. Inject into controllers as needed

## Production Considerations

**Security**: Complete tenant isolation, no cross-tenant data access possible
**Performance**: Connection pooling, async operations, pagination support
**Monitoring**: Health checks, structured logging, error tracking
**Scalability**: Stateless design, can run multiple instances
**Configuration**: Environment-specific settings via appsettings files