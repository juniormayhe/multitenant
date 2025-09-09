# Multi-Tenant .NET 8 WebAPI

A comprehensive multitenant .NET 8 WebAPI that routes database operations to different MongoDB instances based on tenant identification through multiple resolution strategies.

## Features

- **Multiple Tenant Resolution Strategies**: HTTP headers, JWT claims, subdomains, and query parameters
- **Database-per-Tenant Architecture**: Complete tenant isolation at the database level
- **MongoDB Integration**: Fully-featured CRUD operations with connection pooling
- **Comprehensive Health Checks**: Monitor API and database connectivity per tenant
- **Global Error Handling**: Centralized exception handling with detailed error responses
- **Swagger Documentation**: Interactive API documentation with tenant context
- **Production Ready**: Logging, monitoring, and error handling

## Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐
│   API Request   │───▶│ Tenant Resolution │───▶│ Database Router │
│ (with tenantId) │    │    Middleware     │    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘
                                                          │
                       ┌──────────────────────────────────┼──────────────────────────────────┐
                       │                                  │                                  │
                       ▼                                  ▼                                  ▼
              ┌─────────────────┐               ┌─────────────────┐               ┌─────────────────┐
              │   Tenant 1 DB   │               │   Tenant 2 DB   │               │   Tenant N DB   │
              │ MongoDB:27018    │               │ MongoDB:27019    │               │ MongoDB:270XX    │
              └─────────────────┘               └─────────────────┘               └─────────────────┘
```

## Getting Started

### Prerequisites

- Docker and Docker Compose
- .NET 8.0 SDK (for development)

### Running the Application

1. **Start the MongoDB databases**:
   ```bash
   docker-compose up -d
   ```

2. **Run the API** (if you have .NET 8 installed):
   ```bash
   cd MultiTenantApi
   dotnet run
   ```

3. **Access the API**:
   - API: `http://localhost:5000`
   - Swagger UI: `http://localhost:5000/`
   - Liveness Probe: `http://localhost:5000/liveness`
   - Readiness Probe: `http://localhost:5000/readiness`

### Tenant Resolution Methods

The API supports multiple ways to specify the tenant:

#### 1. HTTP Header (Primary)
```bash
curl -H "tenantId: tenant1" http://localhost:5000/api/documents
```

#### 2. JWT Claims
```bash
curl -H "Authorization: Bearer <jwt-with-tenantId-claim>" http://localhost:5000/api/documents
```

#### 3. Subdomain
```bash
curl http://tenant1.localhost:5000/api/documents
```

#### 4. Query Parameter
```bash
curl http://localhost:5000/api/documents?tenant=tenant1
```

## API Endpoints

### Core Endpoints
- `GET /liveness` - Kubernetes liveness probe
- `GET /readiness` - Kubernetes readiness probe

### Document Management (Example Entity)
- `GET /api/documents` - List documents (supports pagination)
- `GET /api/documents/{id}` - Get document by ID
- `POST /api/documents` - Create new document
- `PUT /api/documents/{id}` - Update existing document
- `DELETE /api/documents/{id}` - Delete document
- `GET /api/documents/search?name=...` - Search documents by name
- `GET /api/documents/count` - Get document count

## Configuration

The application is configured via `appsettings.json`:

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

## Development

### Project Structure
```
MultiTenantApi/
├── Controllers/          # API controllers
├── Models/              # Data models and DTOs
├── Services/            # Business logic and tenant services
├── Middleware/          # Custom middleware for tenant resolution
├── Infrastructure/      # Database connection and health checks
├── Repositories/        # Data access layer
├── Configuration/       # Configuration classes
└── Program.cs          # Application entry point
```

### Adding New Tenants

1. Add tenant configuration to `appsettings.json`
2. Start new MongoDB container with appropriate credentials
3. Update `docker-compose.yml` if needed
4. Restart the application

### Adding New Entities

1. Create model class in `Models/` folder
2. Create controller inheriting from `ControllerBase`
3. Inject `IRepository<YourEntity>` in the controller
4. Use the repository for CRUD operations

## Docker Support

### Building the API Image
```bash
docker build -t multitenant-api .
```

### Running Everything with Docker Compose
```bash
docker-compose -f docker-compose.full.yml up -d
```

## Health Monitoring

The API provides Kubernetes-standard health checks:

- **Liveness Probe**: Determines if the application is alive and should be restarted
- **Readiness Probe**: Determines if the application is ready to receive traffic
- **Database Health**: Connectivity to each tenant database

Access health checks at:
- `/liveness` - Kubernetes liveness probe
- `/readiness` - Kubernetes readiness probe

## Security Considerations

- Each tenant has isolated database access
- Connection strings are securely managed
- No cross-tenant data access possible
- Global exception handling prevents information leakage
- JWT token validation for authentication-based routing

## Error Handling

The API includes comprehensive error handling:

- **Global Exception Middleware**: Catches and formats all exceptions
- **Tenant Validation**: Ensures valid tenant access
- **Database Error Handling**: MongoDB-specific error translation
- **Structured Error Responses**: Consistent error format across all endpoints

## Monitoring and Logging

- **Structured Logging**: Comprehensive logging with tenant context
- **Health Checks**: Monitor database connectivity per tenant
- **Request Tracing**: Track requests through the tenant resolution pipeline
- **Error Tracking**: Detailed error logging and reporting