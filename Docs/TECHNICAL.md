# 🛠️ Kundera Technical Documentation

This document provides comprehensive technical details about Kundera's architecture, implementation, and extensibility patterns.

## 📋 Table of Contents

- [System Architecture](#-system-architecture)
- [Technology Stack](#-technology-stack)
- [Data Flow](#-data-flow)
- [Abstractions & Extensibility](#-abstractions--extensibility)
- [Performance & Scalability](#-performance--scalability)
- [Monitoring & Observability](#-monitoring--observability)
- [API Reference](#-api-reference)
- [Events & Messaging](#-events--messaging)
- [🌉 Arch Gateway Integration](#-arch-gateway-integration)
- [Architecture Diagrams](#-architecture-diagrams)

## 🏛️ System Architecture

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Client Apps   │    │  Load Balancer  │    │   Monitoring    │
│                 │    │   (Nginx/HA)    │    │   (Grafana)     │
│ • Web Apps      │◄──►│                 │    │                 │
│ • Mobile Apps   │    │ • SSL/TLS       │    │ • Dashboards    │
│ • APIs          │    │ • Rate Limiting │    │ • Alerts        │
└─────────────────┘    └─────────────────┘    └─────────────────┘
                                                          ▲
┌─────────────────┐    ┌─────────────────┐           ┌────┴────┐
│  Kundera API    │    │   Caching       │           │ Metrics │
│   Gateway       │    │   Layer         │           │ Export  │
│                 │    │                 │           │         │
│ • FastEndpoints │◄──►│ • Redis L2      │           │ • Prometheus │
│ • Authentication│    │ • In-Memory L1  │           └─────────┘
│ • Authorization │    │ • Cache Warming │
└─────────────────┘    └─────────────────┘
         ▲
    ┌────┼────┐
    │         │
┌───▼──┐  ┌───▼──┐    ┌─────────────────┐
│ Core │  │  App │    │   Data Layer    │
│      │  │      │    │                 │
│ • Domain│ • API  │◄──►│ • PostgreSQL   │
│ • Business│• Middleware│  │ • EF Core     │
│ • Logic │  │ • Jobs │    │ • Migrations  │
└───────┘  └───────┘    └─────────────────┘
         ▲                        ▲
         │                        │
    ┌────┼────┐              ┌────┼────┐
    │ Event  │              │ Message │
    │ Stream │              │  Queue  │
    └────────┘              └────────┘
```

## 🛠️ Technology Stack

| Layer | Technology | Purpose | Version |
|-------|------------|---------|---------|
| **Framework** | .NET 9.0 | Runtime and core framework | 9.0 |
| **API** | FastEndpoints | High-performance API framework | 5.0+ |
| **Database** | PostgreSQL | Primary data store with JSONB support | 15+ |
| **ORM** | Entity Framework Core | Data access and migrations | 9.0 |
| **Caching** | Redis + In-Memory | Multi-level caching strategy | StackExchange.Redis 2.7+ |
| **Messaging** | RabbitMQ | Event streaming and async communication | 3.12+ |
| **Scheduling** | Quartz.NET | Background job processing | 3.8+ |
| **Monitoring** | Elastic APM | Application performance monitoring | 1.25+ |
| **Container** | Docker | Application containerization | 24.0+ |
| **Event Framework** | CAP | Distributed transaction and event bus | 8.0+ |

## 📦 Project Structure

```
Kundera/
├── Core/                    # Domain layer & business logic
│   ├── Auth/               # Authentication & authorization domain
│   │   ├── Authorizations/ # Authorization logic
│   │   ├── Credentials/    # Credential management
│   │   └── Sessions/       # Session management
│   ├── Groups/             # Group management domain
│   ├── Users/              # User management domain
│   ├── Roles/              # Role & permission domain
│   ├── Services/           # Service & scope domain
│   ├── Permissions/        # Permission domain
│   ├── Hashing/           # Password hashing abstractions
│   └── BaseEntity.cs      # Base entity definitions
├── Application/            # Application layer
│   ├── Auth/               # Authentication endpoints
│   ├── Users/              # User management endpoints
│   ├── Groups/             # Group management endpoints
│   ├── Roles/              # Role management endpoints
│   ├── Permissions/        # Permission management endpoints
│   ├── Services/           # Service management endpoints
│   ├── Scopes/             # Scope management endpoints
│   └── ExceptionHandlerMiddleware.cs
├── Data/                   # Data access layer
│   ├── Data.Abstractions/  # Core data abstractions
│   ├── Data.EFCore/        # Entity Framework implementation
│   ├── Data.Redis/         # Redis implementation
│   └── Caching/            # Caching abstractions & implementations
├── KunderaNet/             # Client SDK libraries
│   ├── KunderaNet.AspNetCore.Authorization/
│   ├── KunderaNet.FastEndpoints.Authorization/
│   ├── KunderaNet.Services.Authorization.Abstractions/
│   ├── KunderaNet.Services.Authorization.Http/
│   └── KunderaNet.Services.Authorization.Mock/
└── Tests/                  # Test projects
```

## 🔄 Data Flow

### Authentication Flow

1. **Client Request** → API Gateway → Cache Check → Database → Token Generation
2. **Token Generation**: JWT creation with claims and expiration
3. **Cache Storage**: Session data cached in Redis for fast retrieval
4. **Response**: Return JWT token and session information

### Authorization Flow

1. **API Request**: Client sends request with Authorization header
2. **Token Validation**: Verify JWT signature and claims
3. **Cache Lookup**: Check session validity in Redis cache
4. **Permission Evaluation**: Evaluate user roles and permissions
5. **Policy Decision**: Grant or deny access based on policies

### Background Processing

1. **Job Scheduling**: Quartz.NET schedules cleanup jobs
2. **Database Cleanup**: Remove expired credentials and sessions
3. **Metrics Collection**: Gather performance metrics
4. **Event Processing**: Handle domain events and notifications

## 🏗️ Abstractions & Extensibility

### Repository Pattern

All data operations go through repository interfaces defined in the Core layer:

```csharp
// Core/Users/IUserRepository.cs
public interface IUserRepository
{
    Task AddAsync(User entity, CancellationToken cancellationToken = default);
    Task<User?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(User entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
```

### Database Provider Abstraction

```csharp
// Data/Data.Abstractions/DataOptions.cs
public sealed class DataOptions
{
    public IServiceCollection Services { get; init; } = default!;
}

// Extension methods for different database providers
public static class DataOptionsExtension
{
    public static void UseEntityFramework(this DataOptions dataOptions, Action<DbContextOptionsBuilder> optionsAction)
    public static void UseRedis(this DataOptions dataOptions, IConfiguration configuration)
    public static void UseMongoDB(this DataOptions dataOptions, string connectionString)
}
```

### Caching Abstractions

```csharp
// Data/Caching/Data.Caching.Abstractions/CachingOptions.cs
public sealed class CachingOptions
{
    public required IServiceCollection Services { get; init; } = default!;
}

// Multiple caching implementations
public static class CachingOptionsExtension
{
    public static void UseInMemory(this CachingOptions cachingOptions)
    public static void UseRedis(this CachingOptions cachingOptions, IConfiguration configuration)
    public static void UseDistributedSqlServer(this CachingOptions cachingOptions, string connectionString)
}
```

### Message Broker Abstractions

Kundera uses CAP (Distributed Transaction Framework) for message broker abstraction:

```csharp
// Supports multiple message brokers through CAP
builder.Services.AddCap(options =>
{
    // RabbitMQ
    options.UseRabbitMQ(op => { /* config */ });

    // Kafka
    options.UseKafka(kafkaOptions => { /* config */ });

    // Azure Service Bus
    options.UseAzureServiceBus(azureOptions => { /* config */ });

    // Amazon SQS
    options.UseAmazonSQS(amazonOptions => { /* config */ });
});
```

## ⚡ Performance & Scalability

### Caching Strategy

**Multi-Level Caching Architecture:**
- **L1 Cache**: In-memory cache for frequently accessed data
- **L2 Cache**: Redis distributed cache for shared data across instances
- **Cache Warming**: Pre-populated caches for critical data
- **Event-Driven Invalidation**: Domain events trigger cache invalidation

**Performance Metrics:**
- Authentication: < 10ms average response time
- Authorization: < 5ms policy evaluation
- Session Validation: < 3ms with Redis caching
- Concurrent Users: Supports 10,000+ concurrent authentications

### Database Optimization

**Entity Framework Core Configuration:**
```csharp
// Optimized for performance
optionsBuilder.UseNpgsql(connectionString, npgsqlOptions =>
{
    npgsqlOptions.EnableRetryOnFailure(3);
    npgsqlOptions.CommandTimeout(30);
});

// Query optimization with compiled queries
private static readonly Func<AppDbContext, Guid, Task<User?>> GetUserByIdCompiled =
    EF.CompileAsyncQuery((AppDbContext context, Guid userId) =>
        context.Users.FirstOrDefault(u => u.Id == userId));
```

### Horizontal Scaling

**Stateless Design:**
- All session state stored in Redis
- No server affinity requirements
- Load balancer can distribute requests freely

**Database Scaling:**
- Read/write splitting support
- Connection pooling optimization
- Query result caching

## 📊 Monitoring & Observability

### Health Checks

Kundera exposes comprehensive health endpoints:

```csharp
// Health checks configuration
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString, name: "database")
    .AddRedis(redisConnectionString, name: "redis")
    .AddRabbitMQ(rabbitMqConnectionString, name: "rabbitmq")
    .AddUrlGroup(new Uri("https://api.kundera.com/health"), name: "external-api");

// Endpoints
GET /health          // Overall health
GET /health/database // Database connectivity
GET /health/cache    // Cache systems
GET /health/queue    // Message queues
```

### Metrics Collection

**Prometheus Integration:**
```csharp
// Metrics export
builder.Services.AddMetrics();
app.UseMetrics();

// Key metrics exposed:
// - Authentication latency
// - Authorization decisions
// - Cache hit rates
// - Database connection pool utilization
// - Background job performance
// - Event processing rates
```

### Application Performance Monitoring

**Elastic APM Configuration:**
```csharp
// APM monitoring
builder.Services.AddAllElasticApm(builder.Configuration);
app.UseAllElasticApm(builder.Configuration);

// Tracks:
// - Transaction tracing
// - Database queries
// - External HTTP calls
// - Error tracking
// - Performance bottlenecks
```

## 🔧 API Reference

### REST API Endpoints

#### Authentication
```http
POST /api/v1/auth/login
Content-Type: application/json

{
  "username": "user@example.com",
  "password": "password",
  "scopeId": "scope-guid"
}

Response:
{
  "token": "jwt-token-here",
  "expiresIn": 3600,
  "tokenType": "Bearer",
  "sessionId": "session-guid"
}
```

#### User Management
```http
GET /api/v1/users
GET /api/v1/users/{id}
POST /api/v1/users
PUT /api/v1/users/{id}
DELETE /api/v1/users/{id}
```

#### Role & Permission Management
```http
GET /api/v1/roles
POST /api/v1/roles
PUT /api/v1/roles/{id}/permissions
GET /api/v1/permissions
```

### OpenAPI Specification

Interactive API documentation available at:
```
http://localhost:1002/swagger
```

### Rate Limiting

Built-in rate limiting protection:

```csharp
// Configure rate limiting
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("auth", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 10;
    });
});
```

## 📝 Events & Messaging

### Event Types

#### Authentication Events
- `kundera.auth.login.success`
- `kundera.auth.login.failed`
- `kundera.auth.logout`
- `kundera.auth.token.refresh`

#### User Management Events
- `kundera.users.created`
- `kundera.users.updated`
- `kundera.users.status.changed`
- `kundera.users.deleted`
- `kundera.users.group.joined`
- `kundera.users.group.removed`

#### Session Events
- `kundera.sessions.created`
- `kundera.sessions.expired`
- `kundera.sessions.terminated`

### Message Broker Integration

**CAP Framework Configuration:**
```csharp
builder.Services.AddCap(options =>
{
    options.UseRabbitMQ(op =>
    {
        op.HostName = configuration["RabbitMQ:HostName"];
        op.UserName = configuration["RabbitMQ:UserName"];
        op.Password = configuration["RabbitMQ:Password"];
    });

    options.UsePostgreSql(capOptions =>
    {
        capOptions.ConnectionString = configuration.GetConnectionString("Default");
        capOptions.Schema = "events";
    });

    // Event processing
    options.FailedRetryCount = 3;
    options.SucceedMessageExpiredAfter = 60 * 5; // 5 minutes
});
```

### Event Handlers

**Domain Event Processing:**
```csharp
public class UserCreatedEventHandler : ICapSubscribe
{
    [CapSubscribe("kundera.users.created")]
    public async Task HandleUserCreated(UserCreatedEvent @event)
    {
        // Process user creation event
        await SendWelcomeEmail(@event.User);
        await UpdateAnalytics(@event.User);
    }
}
```

## 🎨 Architecture Diagrams

### Authentication Flow
```mermaid
flowchart TD
    A[Client Request] --> B{Validate Credentials}
    B -->|Invalid| C[Return 401]
    B -->|Valid| D[Create Session]
    D --> E[Generate JWT Token]
    E --> F[Return Token + Session Info]
    F --> G[Cache Session Data]
```

### Authorization Flow
```mermaid
flowchart TD
    A[API Request] --> B{Valid Token?}
    B -->|No| C[Return 401]
    B -->|Yes| D{Check Session Cache}
    D -->|Expired| E[Return 401]
    D -->|Valid| F{Check Permissions}
    F -->|Denied| G[Return 403]
    F -->|Granted| H[Execute Request]
```

### System Modules
![System Modules](architucture.png)

### Project Structure
![Project Structure](project_diagram.png)

### Database Schema
![Database Schema](db_schema.png)

---

## 🌉 Arch Gateway Integration

This section provides detailed technical information about integrating Kundera with the [Arch API Gateway](https://github.com/rsplumber/Arch).

### Architecture Overview

Arch + Kundera creates a powerful enterprise microservices platform:

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   API Clients   │    │     Arch        │    │   Kundera       │
│                 │    │   Gateway       │    │   Identity      │
│ • Browsers      │◄──►│ • Request       │◄──►│ • User Store    │
│ • Mobile Apps   │    │   Routing       │    │ • Permissions   │
│ • External APIs │    │ • Auth/AuthZ    │    │ • Sessions      │
└─────────────────┘    │ • Load Balance  │    └─────────────────┘
                       │ • Rate Limit    │             ▲
                       │ • Encryption    │             │
                       └─────────────────┘             │
                              ▲                       │
                              │                       │
                       ┌──────┼──────┐         ┌──────┼──────┐
                       │  Business    │         │ Infrastructure │
                       │ Services     │         │                │
                       │ • User API   │◄────────┤ • PostgreSQL   │
                       │ • Order API  │         │ • Redis Cache  │
                       │ • Product API│         │ • RabbitMQ     │
                       └─────────────┘         └─────────────┘
```

### Integration Components

#### 1. Authorization Middleware

Arch uses the `KunderaAuthorizationMiddleware` to handle authentication and authorization:

```csharp
public sealed class KunderaAuthorizationMiddleware : AuthorizationMiddleware
{
    protected override async Task InvokeAsync(
        HttpContext context,
        EndpointDefinition endpointDefinition,
        RequestInfo requestInfo,
        RequestDelegate next)
    {
        // Extract permissions/roles from endpoint metadata
        var allowedPermissions = endpointDefinition.ExtractPermissions();
        var allowedRoles = endpointDefinition.ExtractRoles();

        // Validate authorization header
        if (!requestInfo.HasAuthorizationHeader())
        {
            await context.Response.SendUnauthorizedAsync();
            return;
        }

        // Call Kundera authorization service
        var authorizeService = context.Resolve<IAuthorizeService>();
        var (code, authorizedResponse) = await authorizeService
            .AuthorizePermissionAsync(token, allowedPermissions, requestInfo.Headers);

        if (code != 200 || authorizedResponse is null)
        {
            await context.Response.SendAuthorizationFailedAsync(code);
            return;
        }

        // Attach user context for downstream services
        requestInfo.AttachTempUserTokenToHeader(
            serviceSecret,
            authorizedResponse.UserId,
            authorizedResponse.ServiceId,
            authorizedResponse.ScopeId);

        await next(context);
    }
}
```

#### 2. Service Configuration

Services are configured with endpoint definitions that include authorization metadata:

```json
{
  "serviceConfig": {
    "name": "order-service",
    "baseUrls": ["http://order-service:8080"],
    "meta": {
      "service_secret": "order-service-secret-key"
    },
    "endpointDefinitions": [
      {
        "pattern": "/api/orders",
        "method": "GET",
        "meta": {
          "permissions": "orders.read"
        }
      },
      {
        "pattern": "/api/orders",
        "method": "POST",
        "meta": {
          "roles": "customer,admin"
        }
      }
    ]
  }
}
```

### Configuration Examples

#### Arch Program.cs Setup

```csharp
using Arch;
using Arch.Authorization.Kundera;
using Arch.Data.EF;
using Arch.Data.Caching.InMemory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddArch(options =>
{
    // Configure data layer
    options.ConfigureData(dataOptions =>
    {
        dataOptions.UseEntityFramework(optionsBuilder =>
            optionsBuilder.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
        dataOptions.AddCaching(cachingOptions => cachingOptions.UseInMemory());
    });

    // Enable Kundera authorization
    options.AddAuthorization(authorizationOptions =>
        authorizationOptions.UseKundera(builder.Configuration));
});

var app = builder.Build();

app.UseArch(options =>
{
    // Configure authorization in request pipeline
    options.BeforeDispatching(dispatchingOptions =>
    {
        dispatchingOptions.UseAuthorization(executionOptions =>
            executionOptions.UseKundera(builder.Configuration));
    });
});

await app.RunAsync();
```

#### Kundera Configuration

```json
// appsettings.json
{
  "Kundera": {
    "BaseUrl": "https://kundera-identity:1002",
    "ServiceSecret": "arch-gateway-secret",
    "Timeout": "00:00:30"
  }
}
```

### Advanced Integration Patterns

#### Service-to-Service Communication

```csharp
// Arch handles secure inter-service communication
public class OrderService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public OrderService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<Order> GetOrderAsync(string orderId, string userToken)
    {
        var client = _httpClientFactory.CreateClient("ArchGateway");

        // Attach service credentials
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {userToken}");

        // Arch validates and routes the request
        var response = await client.GetAsync($"/order-service/api/orders/{orderId}");
        return await response.Content.ReadFromJsonAsync<Order>();
    }
}
```

#### Performance Optimization

```csharp
// Configure distributed caching for authorization decisions
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:ConnectionString"];
    options.InstanceName = "kundera-auth-cache:";
});
```

## 📚 Additional Resources

- [Getting Started Guide](../README.md#getting-started)
- [Client Libraries Guide](../README.md#client-libraries)
- [Deployment Guide](../README.md#deployment)
- [Contributing Guide](../CONTRIBUTING.md)
- [API Documentation](https://localhost:1002/swagger)
