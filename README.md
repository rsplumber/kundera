# Kundera – Identity and Access Management for .NET

[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-9.0-purple.svg)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-Ready-blue.svg)](https://www.docker.com/)

Kundera is a modular, self‑hosted identity and access management (IAM) system for modern .NET applications. It provides authentication, authorization (RBAC/ABAC), session management, and observability with a clean, extensible architecture.

- **Modular**: Swap databases (EF Core, Redis) and message brokers (RabbitMQ, Kafka) via abstractions
- **Fast**: Multi‑level caching (in‑memory + Redis) and stateless design for horizontal scaling
- **Developer‑friendly**: Clear APIs, SDKs for ASP.NET Core and FastEndpoints, OpenAPI docs
- **Production‑ready**: Health checks, metrics, background jobs, and containerized runtime

## Table of Contents
- [Getting started](#getting-started)
- [Usage](#usage)
- [Configuration](#configuration)
- [Comparison](#comparison)
- [Client libraries](#client-libraries)
- [Deployment](#deployment)
- [Monitoring](#monitoring)
- [Contributing](#contributing)
- [License](#license)

## Getting started

### Prerequisites
- .NET 9 SDK
- PostgreSQL and Redis (local or managed)
- Docker (optional)

### Run from source
1. Configure connection strings in `Application/appsettings.Development.json`.
2. From the `Application/` directory, restore, build, and run:

```bash
cd Application
DOTNET_ENVIRONMENT=Development dotnet restore && dotnet build && dotnet run
```

### Run with Docker

```bash
docker build -t kundera .
docker run --name kundera -p 1002:1002 \
  -e ConnectionStrings__Default="Host=...;Database=...;Username=...;Password=..." \
  -e Redis__ConnectionString="localhost:6379" \
  kundera
```

Notes:
- The container entrypoint runs `Application.dll` and exposes port `1002`.
- Provide environment variables via `-e` flags or an env file. See configuration docs below.

## Usage

Add Kundera authentication/authorization to an ASP.NET Core app.

```csharp
// Program.cs
builder.Services.AddAuthentication(KunderaDefaults.Scheme)
    .AddKundera(builder.Configuration, k => k.UseHttpService(builder.Configuration));
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
```

Protect controllers and add policies:

```csharp
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProtectedController : ControllerBase
{
    [HttpGet("protected")]
    public IActionResult GetProtectedData() => Ok("This is protected!");
}

[Authorize(Policy = "AdminOnly")]
[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    [HttpPost("users")]
    public async Task<IActionResult> CreateUser(CreateUserRequest request)
        => Ok(await CreateUserAsync(request));
}
```

FastEndpoints example:

```csharp
public class CreateUserEndpoint : Endpoint<CreateUserRequest, CreateUserResponse>
{
    [KunderaAuthorize("users.create", "admin")]
    public override async Task HandleAsync(CreateUserRequest req, CancellationToken ct)
    {
        var response = await CreateUserAsync(req);
        await SendAsync(response, cancellation: ct);
    }
}
```

## Configuration

- Storage: Entity Framework Core (PostgreSQL) and Redis are supported out of the box.
- Messaging: RabbitMQ via CAP; Kafka and others are pluggable.
- Caching: In‑memory L1 + Redis L2 with event‑driven invalidation.

See [TECHNICAL](Docs/TECHNICAL.md) for detailed configuration, environment variables, and architecture notes.

## Comparison

Kundera focuses on modularity, self‑hosting, and performance:
- Self‑hosted with Docker/Kubernetes support
- Multi‑level caching and stateless session validation
- Clean abstractions to swap data and messaging providers

For the full feature matrix, see [COMPARISON](Docs/COMPARISON.md).

## Client libraries

Client SDKs and integrations live under `KunderaNet/`:
- `KunderaNet.AspNetCore.Authorization`
- `KunderaNet.FastEndpoints.Authorization`
- `KunderaNet.Services.Authorization.Http`
- `KunderaNet.Services.Authorization.Abstractions`
- `KunderaNet.Services.Authorization.Mock`

## Deployment

- [Dockerfile](Dockerfile) provided; the container exposes port `1002`.
- For Kubernetes and advanced setups, see [TECHNICAL](Docs/TECHNICAL.md).

## Monitoring

- Health checks and metrics endpoints available; see [TECHNICAL](Docs/TECHNICAL.md) and [TROUBLESHOOTING](Docs/TROUBLESHOOTING.md).

## Contributing

Contributions are welcome. Please read [CONTRIBUTING](CONTRIBUTING.md) and open an issue or pull request.

## License

This project is licensed under the MIT License — see [LICENSE](LICENSE).
