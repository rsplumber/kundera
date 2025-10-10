# 🔧 Troubleshooting Guide

This guide helps you diagnose and resolve common issues with Kundera Identity Management System.

## 📋 Table of Contents

- [Quick Diagnostics](#quick-diagnostics)
- [Authentication Issues](#authentication-issues)
- [Authorization Issues](#authorization-issues)
- [Database Issues](#database-issues)
- [Caching Issues](#caching-issues)
- [Performance Issues](#performance-issues)
- [Integration Issues](#integration-issues)
- [Deployment Issues](#deployment-issues)
- [Monitoring & Logs](#monitoring--logs)

## 🔍 Quick Diagnostics

### Health Check Endpoints

Check system health using built-in endpoints:

```bash
# Overall system health
curl http://localhost:1002/health

# Database connectivity
curl http://localhost:1002/health/database

# Cache system status
curl http://localhost:1002/health/cache

# Message queue status
curl http://localhost:1002/health/queue
```

### Log Level Configuration

Enable debug logging for troubleshooting:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft": "Warning",
      "Microsoft.AspNetCore": "Debug",
      "Kundera": "Debug"
    }
  }
}
```

### Common Diagnostic Commands

```bash
# Check database connectivity
dotnet ef database update --project Application/Application.csproj

# Test Redis connection
redis-cli ping

# Check RabbitMQ status
rabbitmqctl status

# View application logs
docker logs kundera-app

# Check container resource usage
docker stats kundera-app
```

## 🔐 Authentication Issues

### "Invalid credentials" Error

**Symptoms:**
- Login attempts fail with "Invalid credentials"
- User exists in database but cannot authenticate

**Possible Causes:**
1. **Password hashing mismatch**
2. **Incorrect hash algorithm configuration**
3. **Database encoding issues**

**Solutions:**

```csharp
// Check password hashing configuration
var hashingService = serviceProvider.GetRequiredService<IHashService>();
var hashedPassword = await hashingService.HashAsync("salt", password);

// Verify hash algorithm matches stored passwords
// Check if HMAC-SHA256 is configured correctly
```

**Debug Steps:**
```bash
# Enable authentication logging
curl -X POST http://localhost:1002/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"testuser","password":"testpass","scopeId":"default"}' \
  -v
```

### Token Validation Failures

**Symptoms:**
- API requests return 401 Unauthorized
- JWT tokens are rejected

**Possible Causes:**
1. **Token expiration**
2. **Invalid signature**
3. **Clock skew between services**

**Solutions:**

```csharp
// Check token expiration
var tokenHandler = new JwtSecurityTokenHandler();
var jwtToken = tokenHandler.ReadJwtToken(token);
var expiration = jwtToken.ValidTo;

// Verify signing key configuration
services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "kundera",
            ValidAudience = "kundera-api",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });
```

### Session Issues

**Symptoms:**
- Users logged out unexpectedly
- Session data lost

**Possible Causes:**
1. **Redis connection issues**
2. **Session timeout configuration**
3. **Memory pressure on Redis**

**Debug Commands:**
```bash
# Check Redis connectivity
redis-cli -h localhost ping

# View active sessions
redis-cli keys "kundera:session:*"

# Check session TTL
redis-cli ttl "kundera:session:user123"
```

## 🛡️ Authorization Issues

### Permission Denied Errors

**Symptoms:**
- API returns 403 Forbidden
- User has correct role but access denied

**Possible Causes:**
1. **Role-permission mapping incorrect**
2. **Cache invalidation issues**
3. **Group hierarchy problems**

**Debug Steps:**
```csharp
// Check user roles and permissions
var userRoles = await _userRepository.GetUserRolesAsync(userId);
var rolePermissions = await _roleRepository.GetRolePermissionsAsync(userRoles);

// Verify permission evaluation
var hasPermission = await _authorizationService.CheckPermissionAsync(
    userId, requiredPermission);
```

### Group Inheritance Problems

**Symptoms:**
- Users don't inherit group permissions
- Group hierarchy not working

**Possible Causes:**
1. **Circular group references**
2. **Cache synchronization issues**
3. **Database constraint violations**

**Verification:**
```sql
-- Check for circular references in groups
WITH RECURSIVE group_tree AS (
    SELECT id, parent_id, name, 0 as level
    FROM groups
    WHERE parent_id IS NULL

    UNION ALL

    SELECT g.id, g.parent_id, g.name, gt.level + 1
    FROM groups g
    JOIN group_tree gt ON g.parent_id = gt.id
)
SELECT * FROM group_tree;
```

## 🗄️ Database Issues

### Connection Pool Exhaustion

**Symptoms:**
- "Timeout expired" errors
- Slow database responses
- High connection count

**Solutions:**

```csharp
// Configure connection pooling
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.MaxPoolSize = 100;
        npgsqlOptions.MinPoolSize = 10;
        npgsqlOptions.ConnectionIdleLifetime = TimeSpan.FromMinutes(5);
        npgsqlOptions.CommandTimeout = 30;
    }));
```

### Migration Failures

**Symptoms:**
- Database migration errors
- Schema inconsistencies

**Debug Steps:**
```bash
# Check current migration status
dotnet ef migrations list --project Application/Application.csproj

# Generate new migration
dotnet ef migrations add "FixUserTable" --project Application/Application.csproj

# Apply migrations
dotnet ef database update --project Application/Application.csproj

# Revert last migration (if needed)
dotnet ef database update "PreviousMigrationName" --project Application/Application.csproj
```

### Data Consistency Issues

**Symptoms:**
- Inconsistent user data
- Foreign key constraint violations

**Recovery:**
```sql
-- Check for orphaned records
SELECT u.username
FROM users u
LEFT JOIN user_credentials uc ON u.id = uc.user_id
WHERE uc.id IS NULL;

-- Clean up orphaned data
DELETE FROM users
WHERE id NOT IN (
    SELECT DISTINCT user_id FROM user_credentials
);
```

## 💾 Caching Issues

### Cache Miss Performance

**Symptoms:**
- Slow response times after cache clear
- High database load

**Solutions:**

```csharp
// Configure cache warming
services.AddHostedService<CacheWarmupService>();

public class CacheWarmupService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Warm up frequently accessed data
        await WarmupUserPermissionsAsync();
        await WarmupGroupHierarchiesAsync();
        await WarmupServiceConfigurationsAsync();
    }
}
```

### Redis Connection Issues

**Symptoms:**
- Cache operations failing
- Fallback to database queries

**Debug Steps:**
```bash
# Check Redis connectivity
redis-cli -h localhost -p 6379 ping

# Monitor Redis commands
redis-cli monitor

# Check Redis memory usage
redis-cli info memory

# Clear cache (use with caution)
redis-cli flushdb
```

### Cache Invalidation Problems

**Symptoms:**
- Stale data in cache
- Permissions not updating immediately

**Solutions:**
```csharp
// Implement event-driven cache invalidation
public class UserRoleChangedEventHandler : ICapSubscribe
{
    private readonly IDistributedCache _cache;

    public UserRoleChangedEventHandler(IDistributedCache cache)
    {
        _cache = cache;
    }

    [CapSubscribe("kundera.users.role.changed")]
    public async Task HandleUserRoleChanged(UserRoleChangedEvent @event)
    {
        // Invalidate user-specific cache
        await _cache.RemoveAsync($"user:permissions:{@event.UserId}");
        await _cache.RemoveAsync($"user:roles:{@event.UserId}");
    }
}
```

## ⚡ Performance Issues

### High Latency

**Symptoms:**
- Slow API response times
- Database query timeouts

**Diagnostic Tools:**
```csharp
// Add performance monitoring
services.AddMiniProfiler(options =>
{
    options.RouteBasePath = "/profiler";
    options.EnableServerTimingHeader = true;
});

// Enable detailed timing
app.UseMiniProfiler();
```

**Optimization Steps:**
```csharp
// 1. Add database indexes
await _context.Database.ExecuteSqlRawAsync(@"
    CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_users_username
    ON users (username);

    CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_users_email
    ON users (email);
");

// 2. Optimize queries with compiled queries
private static readonly Func<AppDbContext, string, Task<User?>> GetUserByUsernameCompiled =
    EF.CompileAsyncQuery((AppDbContext context, string username) =>
        context.Users.FirstOrDefault(u => u.Username == username));

// 3. Implement query result caching
[MemoryCache(Expiration = 300)] // 5 minutes
public async Task<List<UserSummary>> GetActiveUsersAsync()
{
    return await _userRepository.GetActiveUsersAsync();
}
```

### Memory Leaks

**Symptoms:**
- Increasing memory usage over time
- OutOfMemory exceptions

**Debug Steps:**
```csharp
// Enable memory diagnostics
services.AddMemoryCache();
services.AddSingleton<IMemoryDiagnostics, MemoryDiagnostics>();

// Check for memory leaks
var diagnostics = serviceProvider.GetRequiredService<IMemoryDiagnostics>();
var report = await diagnostics.GenerateReportAsync();
```

### High CPU Usage

**Symptoms:**
- High CPU utilization
- Slow response times under load

**Performance Analysis:**
```csharp
// Add performance counters
services.AddSingleton<IPerformanceMonitor, PerformanceMonitor>();

// Monitor key metrics
var monitor = serviceProvider.GetRequiredService<IPerformanceMonitor>();
var metrics = await monitor.GetMetricsAsync();
```

## 🔗 Integration Issues

### Arch Gateway Problems

**Symptoms:**
- Requests not reaching Kundera
- Authorization middleware failures

**Debug Steps:**
```bash
# Check Arch gateway logs
docker logs arch-gateway

# Verify endpoint configuration
curl http://arch-gateway/_config/endpoints

# Test direct Kundera connection
curl http://kundera:1002/health
```

### Client SDK Issues

**Symptoms:**
- Authentication failures in client apps
- Token refresh problems

**Debug Configuration:**
```csharp
// Enable detailed client logging
services.AddKunderaHttpClient(options =>
{
    options.BaseAddress = new Uri("https://kundera-api.com");
    options.ServiceSecret = "your-service-secret";
})
.ConfigureLogging(logging =>
{
    logging.LogLevel = LogLevel.Debug;
    logging.IncludeRequestBody = true;
    logging.IncludeResponseBody = true;
});
```

## 🚀 Deployment Issues

### Docker Container Problems

**Symptoms:**
- Container fails to start
- Health checks failing

**Debug Steps:**
```bash
# Check container logs
docker logs kundera-container

# Execute commands in running container
docker exec -it kundera-container /bin/bash

# Check environment variables
docker exec kundera-container env

# Test internal connectivity
docker exec kundera-container curl http://localhost/health
```

### Kubernetes Deployment Issues

**Symptoms:**
- Pods failing to start
- Service mesh communication problems

**Debug Commands:**
```bash
# Check pod status
kubectl get pods -l app=kundera

# View pod logs
kubectl logs -l app=kundera --tail=100

# Check service endpoints
kubectl get endpoints

# Debug network policies
kubectl describe networkpolicy
```

### Load Balancer Issues

**Symptoms:**
- Uneven load distribution
- Session affinity problems

**Configuration:**
```yaml
# NGINX load balancer config
upstream kundera_backend {
    ip_hash;  # Session affinity
    server kundera-1:1002;
    server kundera-2:1002;
    server kundera-3:1002;
}

server {
    listen 80;
    location / {
        proxy_pass http://kundera_backend;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

## 📊 Monitoring & Logs

### Log Analysis

```bash
# Search for specific errors
grep "ERROR" application.log | tail -20

# Find authentication failures
grep "Authentication failed" application.log | wc -l

# Monitor performance metrics
grep "Request took" application.log | awk '{print $NF}' | sort -n | tail -10
```

### Metrics Collection

```csharp
// Prometheus metrics
services.AddMetrics(options =>
{
    options.EndpointPath = "/metrics";
    options.IncludeDefaultMetrics = true;
});

// Custom metrics
public class KunderaMetrics
{
    private readonly Counter _authenticationRequests;
    private readonly Histogram _requestDuration;

    public KunderaMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create("Kundera");
        _authenticationRequests = meter.CreateCounter<int>("auth_requests_total");
        _requestDuration = meter.CreateHistogram<double>("request_duration_seconds");
    }

    public void RecordAuthentication() => _authenticationRequests.Add(1);
    public void RecordRequestDuration(double duration) => _requestDuration.Record(duration);
}
```

### Alert Configuration

```yaml
# Prometheus alerting rules
groups:
  - name: kundera
    rules:
      - alert: HighErrorRate
        expr: rate(http_requests_total{status="500"}[5m]) > 0.1
        for: 5m
        labels:
          severity: critical
        annotations:
          summary: "High error rate detected"

      - alert: DatabaseConnectionIssues
        expr: kundera_db_connections_active > 50
        for: 5m
        labels:
          severity: warning
        annotations:
          summary: "High database connection count"
```

## 🆘 Getting Help

### Community Support

- **GitHub Issues**: Bug reports and feature requests
- **GitHub Discussions**: General questions and community support
- **Stack Overflow**: Technical questions with `kundera` tag
- **Discord**: Real-time community chat

### Professional Support

For enterprise customers with support contracts:

- **Email**: support@kundera.io
- **Phone**: +1 (555) 123-4567
- **Portal**: https://support.kundera.io

### Diagnostic Information

When requesting help, please include:

```bash
# System information
uname -a
dotnet --version
docker --version

# Application version
dotnet --version Application.dll

# Configuration (redact sensitive data)
cat appsettings.json | jq '.ConnectionStrings = "REDACTED"'

# Recent logs
tail -100 application.log
```

---

*This troubleshooting guide is continuously updated. If you encounter an issue not covered here, please [create an issue](https://github.com/your-org/kundera/issues) with detailed information.*
