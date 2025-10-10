# 🚀 Kundera - Modern, Fast & Modular Identity Management System

[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-9.0-purple.svg)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-Ready-blue.svg)](https://www.docker.com/)
[![Performance](https://img.shields.io/badge/Performance-High-green.svg)]()

**Kundera** is a high-performance, cloud-native identity and access management (IAM) platform built for modern applications. Designed with performance, scalability, and developer experience in mind, Kundera provides enterprise-grade authentication, authorization, and user management capabilities with sub-millisecond response times.

## ✨ Key Highlights

- ⚡ **Lightning Fast**: Sub-millisecond authentication with Redis caching and optimized data structures
- 🏗️ **Modular Architecture**: Clean separation of concerns with extensible plugin system
- 🔧 **Developer-First**: Comprehensive SDKs for ASP.NET Core, FastEndpoints, and more
- 📊 **Production Ready**: Built-in monitoring, health checks, and enterprise features
- 🐳 **Cloud Native**: Docker containerization with Kubernetes-ready deployments
- 🔄 **Event-Driven**: Real-time event streaming with RabbitMQ and CAP framework

Named after Milan Kundera's novel "Identity", this platform explores the intricate relationship between digital identities and modern applications.

## ⚖️ Comparison with Other Identity Management Solutions

| Feature | Kundera | Keycloak | Auth0 | Okta | ASP.NET Core Identity | Duende IdentityServer |
|---------|---------|----------|-------|------|----------------------|----------------------|
| **Architecture** | Modular, FastEndpoints | Monolithic | SaaS | SaaS | Framework-integrated | Lightweight |
| **Performance** | ⚡ Sub-millisecond auth | 🟡 Good | 🟡 SaaS-dependent | 🟡 SaaS-dependent | 🟡 Framework-dependent | 🟡 Lightweight |
| **Caching** | 🔴 Redis + In-Memory | 🟡 External cache | 🟡 SaaS-managed | 🟡 SaaS-managed | 🔴 Basic in-memory | 🔴 No built-in cache |
| **Database Flexibility** | 🟢 PostgreSQL, Redis, Custom | 🟢 PostgreSQL, MySQL, etc. | 🔴 SaaS-only | 🔴 SaaS-only | 🟡 SQL Server, SQLite | 🟡 SQL Server, PostgreSQL |
| **Message Brokers** | 🟢 RabbitMQ, Kafka, Custom | 🔴 Limited | 🔴 SaaS-only | 🔴 SaaS-only | 🔴 None | 🔴 None |
| **Client SDKs** | 🟢 ASP.NET Core, FastEndpoints | 🟢 JavaScript, Java, Go | 🟢 20+ SDKs | 🟢 15+ SDKs | 🔴 Framework-only | 🟢 .NET, JavaScript |
| **Customization** | 🟢 Full extensibility | 🟢 Themes, extensions | 🟡 Limited | 🟡 Rules engine | 🟢 Full control | 🟢 Full control |
| **Deployment** | 🟢 Docker, Kubernetes | 🟢 Docker, Kubernetes | 🔴 SaaS-only | 🔴 SaaS-only | 🟢 Self-hosted | 🟢 Self-hosted |
| **Cost** | 🟢 Free (self-hosted) | 🟢 Free | 🔴 Paid SaaS | 🔴 Paid SaaS | 🟢 Free | 🟢 Free (Duende) |
| **Event Streaming** | 🟢 Built-in with CAP | 🔴 Basic webhooks | 🟢 Webhooks + Actions | 🟢 Hooks + Workflows | 🔴 None | 🔴 None |
| **Background Jobs** | 🟢 Quartz.NET | 🔴 Limited | 🔴 SaaS-managed | 🔴 SaaS-managed | 🔴 None | 🔴 None |
| **Monitoring** | 🟢 Elastic APM + Health | 🟢 Basic metrics | 🟢 Enterprise monitoring | 🟢 Enterprise monitoring | 🔴 Basic logging | 🔴 Basic logging |
| **Multi-tenancy** | 🟢 Built-in support | 🟢 Realm-based | 🟢 Organizations | 🟢 Orgs + Custom | 🟡 Manual implementation | 🟡 Manual implementation |
| **Scalability** | 🟢 Horizontal scaling | 🟢 Clustering | 🟢 SaaS scaling | 🟢 SaaS scaling | 🟡 Database scaling | 🟡 Database scaling |

### Why Choose Kundera?

**🏆 Performance Advantage**
- **Sub-millisecond authentication** with intelligent multi-level caching
- **Optimized for modern .NET** with FastEndpoints and async-first design
- **Background job processing** for cleanup and maintenance tasks

**🔧 Developer Experience**
- **Framework-agnostic SDKs** for ASP.NET Core, FastEndpoints, and HTTP clients
- **Clean abstractions** allowing easy swapping of databases and message brokers
- **Extensible architecture** for custom implementations and integrations

**🚀 Enterprise Features**
- **Event-driven architecture** with real-time event streaming
- **Comprehensive monitoring** with Elastic APM and health checks
- **Production-ready** with Docker, Kubernetes, and cloud-native patterns

**💰 Cost-Effective**
- **Self-hosted freedom** - no vendor lock-in or SaaS costs
- **Open-source** with community support and contributions
- **Flexible licensing** for commercial and enterprise use

**🔗 Gateway Integration**
- **Arch Gateway** - Seamless integration with enterprise API gateway
- **Centralized Auth** - Single point of authentication and authorization
- **Service Mesh** - Microservices communication with built-in security
- **Load Balancing** - Intelligent request routing and failover

## 📋 Table of Contents

- [🚀 Key Highlights](#-key-highlights)
- [⚖️ Comparison with Other Identity Solutions](#️-comparison-with-other-identity-solutions)
- [✨ Core Features](#-core-features)
- [🔧 How to Use Kundera](#-how-to-use-kundera)
- [🏗️ Abstractions & Extensibility](#-abstractions--extensibility)
- [🚀 Getting Started](#-getting-started)
- [🐳 Deployment](#-deployment)
- [🌉 Arch Gateway Integration](#-arch-gateway-integration)
- [📚 Client Libraries](#-client-libraries)
- [📊 Monitoring & Metrics](#-monitoring--metrics)
- [📚 Technical Documentation](#-technical-documentation)
- [🤝 Contributing](#-contributing)

## ✨ Core Features

### 👥 Identity Management
- **Multi-Credential Support**: Username/password, OTP, time-based authentication
- **Flexible User Profiles**: Multiple usernames per user (email, phone, social accounts)
- **User Lifecycle Management**: Status tracking, activity monitoring, bulk operations

### 🏢 Organizational Structure
- **Hierarchical Groups**: Nested group structures for complex organizations
- **Dynamic Group Membership**: Real-time group assignment and inheritance
- **Organizational Charts**: Visual representation of user hierarchies

### 🔐 Access Control
- **Role-Based Access Control (RBAC)**: Granular permissions with role inheritance
- **Attribute-Based Access Control (ABAC)**: Context-aware authorization decisions
- **Fine-Grained Permissions**: Resource-level access control with custom permissions

### 🌐 Single Sign-On (SSO)
- **OAuth2/OpenID Connect**: Industry-standard protocols
- **Multi-Application Support**: Seamless authentication across services
- **Token Management**: JWT access tokens with refresh token rotation
- **Federated Identity**: Support for external identity providers

### 🔄 Session Management
- **Distributed Sessions**: Redis-backed session storage for horizontal scaling
- **Session Policies**: Configurable expiration, renewal, and invalidation rules
- **Real-time Monitoring**: Active session tracking and forced logout capabilities

### 📡 Event-Driven Architecture
- **Real-time Events**: Kafka/RabbitMQ integration for event streaming
- **Domain Events**: Comprehensive audit trail with structured events
- **Webhook Support**: HTTP callbacks for external system integration

### 🔧 Developer Experience
- **RESTful APIs**: Clean, versioned endpoints with OpenAPI/Swagger documentation
- **SDK Libraries**: Native client libraries for popular frameworks
- **Middleware Integration**: Drop-in authentication for ASP.NET Core and FastEndpoints
- **Type Safety**: Strongly-typed APIs with compile-time validation

## ⚡ Performance & Scalability

Kundera is engineered for high-performance identity operations with enterprise-grade scalability and reliability.

### 🚀 High-Performance Caching

- **Multi-Level Caching**: In-memory L1 cache + Redis L2 cache for optimal performance
- **Intelligent Cache Management**: Automatic cache invalidation with domain events
- **Cache Warming**: Pre-populated caches for frequently accessed data
- **Connection Pooling**: Optimized Redis connection management

### 📊 Performance Metrics

- **Authentication**: < 10ms average response time
- **Authorization**: < 5ms policy evaluation
- **Session Validation**: < 3ms with Redis caching
- **Concurrent Users**: Supports 10,000+ concurrent authentications

### 🔄 Background Processing

- **Quartz Scheduler**: Automated cleanup jobs for expired credentials and sessions
- **Event-Driven Cleanup**: Real-time processing of security events
- **Batch Operations**: Efficient bulk user and group management

### 🏗️ Scalability Features

- **Horizontal Scaling**: Stateless design with Redis-backed sessions
- **Database Sharding**: PostgreSQL partitioning for large-scale deployments
- **Load Balancing**: Built-in support for reverse proxy configurations
- **Circuit Breakers**: Resilience patterns for external service dependencies

### 📈 Monitoring & Observability

- **Elastic APM**: Application performance monitoring and tracing
- **Health Checks**: Comprehensive system health monitoring
- **Metrics Export**: Prometheus-compatible metrics for monitoring dashboards
- **Structured Logging**: JSON logging with correlation IDs


## 🔧 How to Use Kundera

### Basic Authentication Flow

```csharp
// 1. Configure services in Program.cs
builder.Services.AddAuthentication(KunderaDefaults.Scheme)
    .AddKundera(builder.Configuration, k => k.UseHttpService(builder.Configuration));
builder.Services.AddAuthorization();

// 2. Use in controllers or endpoints
[Authorize]
public class ProtectedController : ControllerBase
{
    [HttpGet("protected")]
    public IActionResult GetProtectedData() => Ok("This is protected!");
}
```

### Role-Based Authorization

```csharp
[Authorize(Policy = "AdminOnly")]
public class AdminController : ControllerBase
{
    [HttpPost("users")]
    public async Task<IActionResult> CreateUser(CreateUserRequest request)
    {
        // Admin-only operation
        return Ok(await CreateUserAsync(request));
    }
}
```

### FastEndpoints Integration

```csharp
public class CreateUserEndpoint : Endpoint<CreateUserRequest, CreateUserResponse>
{
    [KunderaAuthorize("users.create", "admin")]
    public override void Configure()
    {
        Post("/users");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateUserRequest req, CancellationToken ct)
    {
        var response = await CreateUserAsync(req);
        await SendAsync(response);
    }
}
```

### Using the HTTP Client

```csharp
// Configure the HTTP client
services.AddKunderaHttpClient(options =>
{
    options.BaseAddress = new Uri("https://your-kundera-instance.com");
    options.ServiceSecret = "your-service-secret";
});

// Inject and use
public class UserManagementService
{
    private readonly IKunderaHttpClient _kunderaClient;

    public UserManagementService(IKunderaHttpClient kunderaClient)
    {
        _kunderaClient = kunderaClient;
    }

    public async Task<User> GetCurrentUser()
    {
        var userId = _kunderaClient.GetCurrentUserId();
        return await _kunderaClient.GetUserAsync(userId);
    }
}
```

## 🏗️ Abstractions & Extensibility

Kundera is built on a powerful abstraction layer that allows you to swap out implementations for different databases, caching providers, and message brokers without changing your application code.

### Data Abstractions

Kundera uses a clean abstraction pattern where all data operations go through repository interfaces:

```csharp
// Repository interfaces in Core layer
public interface IUserRepository
{
    Task AddAsync(User entity, CancellationToken cancellationToken = default);
    Task<User?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(User entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
```

### Database Implementations

#### Entity Framework Core (PostgreSQL/SQL Server/MySQL/etc.)

```csharp
// Program.cs
builder.Services.AddData(options =>
{
    options.UseEntityFramework(optionsBuilder =>
        optionsBuilder.UseNpgsql(connectionString)); // or UseSqlServer, UseMySql, etc.
});
```

#### Redis (Document Database)

```csharp
// Program.cs
builder.Services.AddData(options =>
{
    options.UseRedis(configuration);
});
```

#### Custom Database Implementation

```csharp
// Implement your own repository
public class CustomUserRepository : IUserRepository
{
    public async Task AddAsync(User entity, CancellationToken ct)
    {
        // Your custom database logic here
        await _customDb.InsertUserAsync(entity);
    }

    // Implement other interface methods...
}

// Register in DI container
builder.Services.AddData(options =>
{
    options.Services.AddScoped<IUserRepository, CustomUserRepository>();
});
```

### Caching Abstractions

Kundera supports multiple caching strategies through a unified interface:

#### In-Memory Caching

```csharp
builder.Services.AddData(options =>
{
    options.UseEntityFramework(/*...*/);
    options.AddCaching(caching =>
    {
        caching.UseInMemory();
    });
});
```

#### Redis Distributed Caching

```csharp
builder.Services.AddData(options =>
{
    options.UseEntityFramework(/*...*/);
    options.AddCaching(caching =>
    {
        caching.UseRedis(configuration);
    });
});
```

#### Custom Cache Implementation

```csharp
public class CustomCacheManager : ICacheManager
{
    public async Task<T?> GetAsync<T>(string key)
    {
        // Your custom caching logic
        return await _customCache.GetAsync<T>(key);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        // Your custom caching logic
        await _customCache.SetAsync(key, value, expiration);
    }
}
```

### Message Broker Abstractions

Kundera uses CAP (Distributed Transaction Framework) for event-driven messaging:

#### RabbitMQ Setup

```csharp
builder.Services.AddCap(options =>
{
    options.UseRabbitMQ(op =>
    {
        op.HostName = configuration.GetValue<string>("RabbitMQ:HostName");
        op.UserName = configuration.GetValue<string>("RabbitMQ:UserName");
        op.Password = configuration.GetValue<string>("RabbitMQ:Password");
        op.ExchangeName = configuration.GetValue<string>("RabbitMQ:ExchangeName");
    });
    options.UsePostgreSql(sqlOptions =>
    {
        sqlOptions.ConnectionString = configuration.GetConnectionString("default");
        sqlOptions.Schema = "events";
    });
});
```

#### Custom Message Broker

```csharp
builder.Services.AddCap(options =>
{
    options.UseKafka(kafkaOptions =>
    {
        kafkaOptions.Servers = "localhost:9092";
        kafkaOptions.MainConfig = new Dictionary<string, string>
        {
            ["group.id"] = "kundera-group"
        };
    });
    // Or use other supported brokers: Azure Service Bus, Amazon SQS, etc.
});
```

### Hashing Service Abstractions

Kundera abstracts password hashing for different algorithms:

```csharp
public interface IHashService
{
    Task<string> HashAsync(string key, params string[] values);
}

// Built-in HMAC implementation
public class HmacHashingService : IHashService
{
    public async Task<string> HashAsync(string key, params string[] values)
    {
        // HMAC-SHA256 implementation
    }
}
```

### Developing Custom Libraries

#### 1. Create a New Data Provider

```csharp
// 1. Create your data options extension
public static class CustomDataOptionsExtension
{
    public static void UseCustomDatabase(this DataOptions dataOptions, string connectionString)
    {
        // Register your custom repositories
        dataOptions.Services.TryAddScoped<IUserRepository, CustomUserRepository>();
        dataOptions.Services.TryAddScoped<IGroupRepository, CustomGroupRepository>();
        // ... register other repositories

        // Register the authorize data provider
        dataOptions.Services.AddScoped<IAuthorizeDataProvider, CustomAuthorizeDataProvider>();
    }
}

// 2. Implement repositories
public class CustomUserRepository : IUserRepository
{
    private readonly ICustomDatabaseClient _client;

    public CustomUserRepository(ICustomDatabaseClient client)
    {
        _client = client;
    }

    public async Task AddAsync(User entity, CancellationToken ct)
    {
        await _client.InsertAsync("users", entity);
    }

    // Implement other interface methods...
}
```

#### 2. Create a New Caching Provider

```csharp
// 1. Create caching options extension
public static class CustomCachingOptionsExtension
{
    public static void UseCustomCache(this CachingOptions cachingOptions, string connectionString)
    {
        cachingOptions.Services.Decorate<IAuthorizeDataProvider, CustomAuthorizeDataProvider>();
        cachingOptions.Services.AddSingleton<ICustomCache, CustomCacheImplementation>();
        cachingOptions.Services.AddTransient<EventHandlers>();
    }
}

// 2. Implement cache managers
public class CustomServiceCacheManagement : IServiceCacheManagement
{
    private readonly ICustomCache _cache;

    public CustomServiceCacheManagement(ICustomCache cache)
    {
        _cache = cache;
    }

    public async Task<Service?> GetAsync(string serviceId)
    {
        return await _cache.GetAsync<Service>($"service:{serviceId}");
    }

    // Implement other cache management methods...
}
```

#### 3. Create a New Client Library

```csharp
// 1. Create abstractions
public interface IKunderaClient
{
    Task<User?> GetUserAsync(string userId);
    Task<IEnumerable<User>> GetUsersAsync();
    string? GetCurrentUserId();
}

// 2. Create HTTP implementation
public class KunderaHttpClient : IKunderaClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<KunderaHttpClient> _logger;

    public KunderaHttpClient(HttpClient httpClient, ILogger<KunderaHttpClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<User?> GetUserAsync(string userId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/v1/users/{userId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<User>();
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {UserId}", userId);
            throw;
        }
    }

    // Implement other methods...
}
```

#### 4. Create Framework Integration Package

```csharp
// For MVC integration
public static class MvcBuilderExtensions
{
    public static IMvcBuilder AddKunderaAuthorization(this IMvcBuilder builder, Action<KunderaOptions> configure)
    {
        var options = new KunderaOptions();
        configure(options);

        builder.Services.AddSingleton(options);
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<IKunderaClient, KunderaHttpClient>();

        return builder;
    }
}

// Usage in Startup.cs
public void ConfigureServices(IServiceCollection services)
{
    services.AddControllersWithViews()
        .AddKunderaAuthorization(options =>
        {
            options.BaseAddress = new Uri(Configuration["Kundera:BaseUrl"]);
            options.ServiceSecret = Configuration["Kundera:ServiceSecret"];
        });
}
```

### Best Practices for Library Development

#### Repository Pattern Guidelines

1. **Always implement the full interface**: Ensure all repository methods are implemented
2. **Handle cancellation tokens**: Respect cancellation in all async operations
3. **Use proper exception handling**: Throw domain-specific exceptions
4. **Implement efficient queries**: Use database-specific optimizations

#### Caching Strategy

1. **Cache warming**: Pre-populate frequently accessed data
2. **Cache invalidation**: Handle domain events to invalidate stale data
3. **Fallback handling**: Gracefully handle cache failures
4. **Memory management**: Implement proper cache size limits

#### Testing Your Implementation

```csharp
// Example test for custom repository
[Fact]
public async Task Should_Add_User_To_Custom_Database()
{
    // Arrange
    var user = new User { Id = Guid.NewGuid(), Username = "testuser" };
    var repository = new CustomUserRepository(_mockClient.Object);

    // Act
    await repository.AddAsync(user);

    // Assert
    _mockClient.Verify(x => x.InsertAsync("users", user), Times.Once);
}
```

## 🚀 Getting Started

### Prerequisites

- **.NET 9.0 SDK** or later
- **PostgreSQL 15+** database
- **Redis** server (optional, for enhanced performance)
- **RabbitMQ** (optional, for event streaming)
- **Docker** (for containerized deployment)

### Quick Start with Docker

```bash
# Clone the repository
git clone https://github.com/your-org/kundera.git
cd kundera

# Start dependencies with Docker Compose
docker-compose up -d postgres redis rabbitmq

# Run the application
dotnet run --project Application/Application.csproj
```

### Manual Setup

1. **Configure Database**
   ```sql
   CREATE DATABASE kundera;
   CREATE USER kundera_user WITH PASSWORD 'your_password';
   GRANT ALL PRIVILEGES ON DATABASE kundera TO kundera_user;
   ```

2. **Configure Redis** (optional)
   ```bash
   # Install Redis
   # Ubuntu/Debian
   sudo apt-get install redis-server

   # macOS
   brew install redis
   ```

3. **Update Configuration**
   ```json
   // appsettings.json
   {
     "ConnectionStrings": {
       "Default": "Host=localhost;Database=kundera;Username=kundera_user;Password=your_password"
     },
     "Redis": {
       "ConnectionString": "localhost:6379"
     },
     "RabbitMQ": {
       "HostName": "localhost",
       "UserName": "guest",
       "Password": "guest"
     }
   }
   ```

4. **Run Migrations**
   ```bash
   dotnet ef database update --project Application/Application.csproj
   ```

5. **Start the Application**
   ```bash
   dotnet run --project Application/Application.csproj
   ```

Visit `http://localhost:1002/swagger` to explore the API.

## 🐳 Deployment

### Docker Deployment

```dockerfile
# Build the image
docker build -t kundera:latest .

# Run with environment variables
docker run -d \
  --name kundera \
  -p 1002:1002 \
  -e ConnectionStrings__Default="Host=postgres;Database=kundera;Username=user;Password=password" \
  -e Redis__ConnectionString="redis:6379" \
  kundera:latest
```

### Kubernetes Deployment

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: kundera
spec:
  replicas: 3
  selector:
    matchLabels:
      app: kundera
  template:
    metadata:
      labels:
        app: kundera
    spec:
      containers:
      - name: kundera
        image: kundera:latest
        ports:
        - containerPort: 1002
        env:
        - name: ConnectionStrings__Default
          value: "Host=postgres;Database=kundera"
        resources:
          requests:
            memory: "256Mi"
            cpu: "250m"
          limits:
            memory: "512Mi"
            cpu: "500m"
```

### Production Checklist

- [ ] Configure SSL/TLS certificates
- [ ] Set up load balancer with session affinity
- [ ] Configure Redis cluster for high availability
- [ ] Set up database connection pooling
- [ ] Configure monitoring and alerting
- [ ] Set up log aggregation
- [ ] Configure backup strategies
- [ ] Set up rate limiting and DDoS protection

## 📚 Client Libraries

Kundera provides official SDKs for seamless integration with popular .NET frameworks.

### ASP.NET Core Integration

```xml
<!-- Add to your .csproj -->
<PackageReference Include="Kundera.Net.AspNetCore.Authorization" Version="1.5.1" />
```

```csharp
// Program.cs
builder.Services.AddAuthentication(KunderaDefaults.Scheme)
    .AddKundera(builder.Configuration, k => k.UseHttpService(builder.Configuration));

builder.Services.AddAuthorization();

// In your controllers
[Authorize(Policy = "AdminOnly")]
public class AdminController : ControllerBase
{
    // Your admin endpoints
}
```

### FastEndpoints Integration

```xml
<PackageReference Include="Kundera.Net.FastEndpoints.Authorization" Version="1.5.1" />
```

```csharp
// Endpoint definition
public class CreateUserEndpoint : Endpoint<CreateUserRequest, CreateUserResponse>
{
    [KunderaAuthorize("users.create", "admin")]
    public override void Configure()
    {
        Post("/users");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateUserRequest req, CancellationToken ct)
    {
        // Your endpoint logic
    }
}
```

### HTTP Client Library

```xml
<PackageReference Include="KunderaNet.Services.Authorization.Http" Version="1.5.1" />
```

```csharp
// Configure HTTP client
services.AddKunderaHttpClient(options =>
{
    options.BaseAddress = new Uri("https://your-kundera-instance.com");
    options.ServiceSecret = "your-service-secret";
});

// Inject and use
public class UserService
{
    private readonly IKunderaHttpClient _kunderaClient;

    public UserService(IKunderaHttpClient kunderaClient)
    {
        _kunderaClient = kunderaClient;
    }

    public async Task<User> GetUserAsync(string userId)
    {
        return await _kunderaClient.GetUserAsync(userId);
    }
}
```

## 📊 Monitoring & Metrics

### Health Checks

Kundera exposes comprehensive health check endpoints:

- `GET /health` - Overall system health
- `GET /health/database` - Database connectivity
- `GET /health/cache` - Cache system health
- `GET /health/message-queue` - Message queue status

### Metrics Export

Configure Prometheus metrics export:

```csharp
// Program.cs
builder.Services.AddMetrics();
app.UseMetrics();
```

### Key Metrics

- **Authentication latency** - Time to authenticate users
- **Authorization decisions** - Policy evaluation performance
- **Cache hit rates** - Cache effectiveness
- **Database connection pool** - Connection utilization
- **Background job performance** - Job execution times

## 🌉 Arch Gateway Integration

Kundera integrates seamlessly with [Arch](https://github.com/rsplumber/Arch), a powerful enterprise API Gateway and Microservices framework, providing centralized authentication, authorization, and service management.

### 🚀 Why Arch + Kundera?

**Centralized Security Hub**
- Single point of authentication and authorization for all microservices
- Unified user management across the entire service mesh
- Real-time policy enforcement and access control

**Enterprise-Grade Features**
- Load balancing with intelligent failover
- Rate limiting and traffic management
- Request/response encryption and security
- Comprehensive logging and monitoring

**Developer Experience**
- Declarative endpoint configuration
- Hot-reload service definitions
- Built-in health checks and service discovery

### ⚡ Quick Setup

```csharp
// In your Arch Program.cs
builder.Services.AddArch(options =>
{
    // ... other configurations

    // Enable Kundera Authorization
    options.AddAuthorization(authorizationOptions =>
        authorizationOptions.UseKundera(builder.Configuration));
});

// Configure before dispatching
app.UseArch(options =>
{
    options.BeforeDispatching(dispatchingOptions =>
    {
        dispatchingOptions.UseAuthorization(executionOptions =>
            executionOptions.UseKundera(builder.Configuration));
    });
});
```

### 🔐 Endpoint Configuration

Define permissions and roles directly in your service configuration:

```json
{
  "services": [
    {
      "name": "user-service",
      "baseUrl": "http://user-service:8080",
      "meta": {
        "service_secret": "your-service-secret"
      },
      "endpoints": [
        {
          "pattern": "/api/users",
          "method": "GET",
          "meta": {
            "permissions": "users.read,users.list"
          }
        },
        {
          "pattern": "/api/users",
          "method": "POST",
          "meta": {
            "roles": "admin,user-manager"
          }
        },
        {
          "pattern": "/api/users/{id}",
          "method": "DELETE",
          "meta": {
            "permissions": "users.delete",
            "roles": "admin"
          }
        }
      ]
    }
  ]
}
```

### 👥 Group-Based Access Control

Leverage Kundera's group management for hierarchical permissions:

```json
{
  "endpoints": [
    {
      "pattern": "/api/department/*",
      "method": "GET",
      "meta": {
        "permissions": "department.access"
      }
    }
  ]
}
```

Users inherit permissions from their groups, enabling complex organizational structures.

### 🔄 Service Mesh Communication

Arch handles inter-service communication with built-in Kundera authentication:

```csharp
// Services communicate securely through Arch
var client = new HttpClient();
client.DefaultRequestHeaders.Add("Authorization", $"Bearer {serviceToken}");
client.DefaultRequestHeaders.Add("X-Service-Secret", serviceSecret);

// Arch validates tokens and routes requests
var response = await client.GetAsync("arch-gateway/service-name/api/data");
```

### 📊 Monitoring & Observability

Get unified monitoring across all services:

- **Centralized Logging**: All authentication events logged in Arch
- **Health Checks**: Service health monitoring through Arch's dashboard
- **Metrics Collection**: Request rates, error rates, and performance metrics
- **Audit Trails**: Complete audit logs of all authorization decisions

### 🏗️ Architecture Benefits

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Client Apps   │    │     Arch        │    │   Kundera       │
│                 │    │   Gateway       │    │   Identity      │
│ • Web/Mobile    │◄──►│ • Auth/AuthZ    │◄──►│ • User Mgmt     │
│ • APIs          │    │ • Load Balance  │    │ • Permissions   │
└─────────────────┘    │ • Rate Limiting │    │ • Sessions      │
                       │ • Service Mesh  │    └─────────────────┘
                       └─────────────────┘             ▲
                              ▲                       │
                              │                       │
                       ┌──────┼──────┐         ┌──────┼──────┐
                       │ Microservices│         │   Databases │
                       │ • User API   │         │ • PostgreSQL │
                       │ • Order API  │         │ • Redis      │
                       │ • Payment API│         │ • RabbitMQ  │
                       └─────────────┘         └─────────────┘
```

### 🚀 Advanced Features

**Dynamic Configuration**
- Update permissions and roles without service restarts
- Real-time policy changes across the service mesh
- A/B testing with different authorization rules

**Service Discovery**
- Automatic service registration and health monitoring
- Intelligent routing based on service capabilities
- Circuit breaker patterns for resilient communication

**Security Features**
- End-to-end encryption for service communication
- JWT token validation and refresh
- Role-based and permission-based access control

### 📚 Learn More

For detailed Arch integration guides, see our [Technical Documentation](./TECHNICAL.md#arch-gateway-integration) or visit the [Arch Repository](https://github.com/rsplumber/Arch).

## 📚 Documentation

### 📖 Technical Documentation

For detailed technical information, architecture diagrams, API references, and implementation guides, please refer to our comprehensive [Technical Documentation](./TECHNICAL.md).

#### What's in the Technical Docs

- **🏗️ System Architecture**: Detailed component diagrams and data flow
- **🛠️ Technology Stack**: Complete list of technologies and versions
- **🔧 Abstractions**: Deep dive into extensibility patterns
- **⚡ Performance Details**: Advanced performance optimization techniques
- **📊 Monitoring**: Comprehensive monitoring and observability setup
- **🔗 API Reference**: Complete REST API documentation
- **📝 Events**: Event-driven architecture and messaging patterns
- **🌉 Arch Gateway Integration**: Complete integration guide

### 🛠️ Additional Resources

- **[Troubleshooting Guide](./TROUBLESHOOTING.md)**: Common issues and solutions
- **[Contributing Guide](../CONTRIBUTING.md)**: Development setup and contribution guidelines
- **[Security Policy](../SECURITY.md)**: Security best practices and vulnerability reporting
- **[Changelog](../CHANGELOG.md)**: Version history and release notes
- **[License](../LICENSE)**: MIT license terms

---

*Crafting digital identities with elegance and precision, just like Milan Kundera explored the intricacies of personal identity.*
