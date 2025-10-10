# 🤝 Contributing to Kundera

We welcome contributions from the community! This document provides guidelines for contributing to the Kundera Identity Management System.

## 📋 Table of Contents

- [Code of Conduct](#code-of-conduct)
- [Getting Started](#getting-started)
- [Development Setup](#development-setup)
- [Project Structure](#project-structure)
- [Development Workflow](#development-workflow)
- [Coding Standards](#coding-standards)
- [Testing](#testing)
- [Documentation](#documentation)
- [Submitting Changes](#submitting-changes)
- [Reporting Issues](#reporting-issues)

## 🤝 Code of Conduct

This project follows a code of conduct to ensure a welcoming environment for all contributors. By participating, you agree to:

- Be respectful and inclusive
- Focus on constructive feedback
- Accept responsibility for mistakes
- Show empathy towards other contributors
- Help create a positive community

## 🚀 Getting Started

### Prerequisites

- **.NET 9.0 SDK** or later
- **PostgreSQL 15+** for development
- **Redis** (optional, for caching)
- **RabbitMQ** (optional, for messaging)
- **Docker & Docker Compose** (recommended for local development)

### Quick Setup

```bash
# Fork and clone the repository
git clone https://github.com/your-username/kundera.git
cd kundera

# Start dependencies with Docker
docker-compose up -d postgres redis rabbitmq

# Build and run
dotnet build
dotnet run --project Application/Application.csproj
```

## 🛠️ Development Setup

### Environment Configuration

Create a local `appsettings.Development.json` in the Application folder:

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Database=kundera_dev;Username=postgres;Password=password"
  },
  "Redis": {
    "ConnectionString": "localhost:6379"
  },
  "RabbitMQ": {
    "HostName": "localhost",
    "UserName": "guest",
    "Password": "guest",
    "ExchangeName": "kundera.events"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Kundera": "Debug"
    }
  }
}
```

### Database Setup

```bash
# Create development database
createdb kundera_dev

# Run migrations
dotnet ef database update --project Application/Application.csproj
```

### IDE Setup

We recommend using:
- **Visual Studio 2022** (17.8+)
- **Visual Studio Code** with C# extensions
- **JetBrains Rider**

## 📁 Project Structure

```
Kundera/
├── Core/                    # Domain layer & business logic
│   ├── Auth/               # Authentication & authorization domain
│   ├── Users/              # User management domain
│   ├── Groups/             # Group management domain
│   ├── Roles/              # Role & permission domain
│   └── Services/           # Service & scope domain
├── Application/            # Application layer (FastEndpoints)
│   ├── Auth/               # Authentication endpoints
│   ├── Users/              # User management endpoints
│   ├── Groups/             # Group management endpoints
│   └── Program.cs          # Application entry point
├── Data/                   # Data access layer
│   ├── Data.Abstractions/  # Repository interfaces
│   ├── Data.EFCore/        # Entity Framework implementation
│   ├── Data.Redis/         # Redis implementation
│   └── Caching/            # Caching abstractions
├── KunderaNet/             # Client SDK libraries
│   ├── AspNetCore.Authorization/
│   ├── FastEndpoints.Authorization/
│   └── Services.Authorization.Http/
├── Tests/                  # Test projects
└── Docs/                   # Documentation
```

## 🔄 Development Workflow

### 1. Choose an Issue

- Check [GitHub Issues](https://github.com/your-org/kundera/issues) for open tasks
- Look for issues labeled `good first issue` or `help wanted`
- Comment on the issue to indicate you're working on it

### 2. Create a Branch

```bash
# Create and switch to a feature branch
git checkout -b feature/your-feature-name

# Or for bug fixes
git checkout -b fix/issue-number-description
```

### 3. Make Changes

- Write clean, readable code
- Add tests for new functionality
- Update documentation if needed
- Follow the coding standards below

### 4. Test Your Changes

```bash
# Run unit tests
dotnet test

# Run integration tests (requires database)
dotnet test --filter "Category=Integration"

# Run all tests with coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=lcov
```

### 5. Commit Changes

```bash
# Stage your changes
git add .

# Commit with a clear message
git commit -m "feat: add user profile picture upload

- Add image upload endpoint
- Validate file types and sizes
- Store images in cloud storage
- Update user model with avatar URL

Closes #123"
```

## 📝 Coding Standards

### C# Guidelines

- Follow [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use file-scoped namespaces
- Prefer `var` when the type is obvious
- Use meaningful variable and method names
- Keep methods small and focused (Single Responsibility Principle)

### Example Code Style

```csharp
// ✅ Good
public async Task<User?> GetUserByIdAsync(Guid userId, CancellationToken ct = default)
{
    var user = await _userRepository.FindAsync(userId, ct);
    if (user is null)
    {
        _logger.LogWarning("User {UserId} not found", userId);
        return null;
    }

    return user;
}

// ❌ Avoid
public async Task<User> GetUser(Guid id)
{
    var u = await _repo.Find(id);
    return u ?? throw new Exception("User not found");
}
```

### Async/Await Patterns

```csharp
// ✅ Always use ConfigureAwait(false) in library code
public async Task<User> GetUserAsync(Guid userId)
{
    var user = await _repository.FindAsync(userId)
        .ConfigureAwait(false);

    return user;
}
```

### Error Handling

```csharp
// ✅ Use domain-specific exceptions
public async Task<User> GetUserAsync(Guid userId)
{
    var user = await _repository.FindAsync(userId);
    if (user is null)
    {
        throw new UserNotFoundException(userId);
    }

    return user;
}
```

### Dependency Injection

```csharp
// ✅ Register services with appropriate lifetimes
public static void AddUserServices(this IServiceCollection services)
{
    services.AddScoped<IUserRepository, UserRepository>();
    services.AddScoped<IUserService, UserService>();
    services.AddSingleton<IUserValidator, UserValidator>();
}
```

## 🧪 Testing

### Unit Tests

```csharp
[Fact]
public async Task Should_Return_User_When_Exists()
{
    // Arrange
    var userId = Guid.NewGuid();
    var expectedUser = new User { Id = userId, Username = "testuser" };
    _mockRepository.Setup(x => x.FindAsync(userId, default))
        .ReturnsAsync(expectedUser);

    // Act
    var result = await _userService.GetUserAsync(userId);

    // Assert
    result.Should().BeEquivalentTo(expectedUser);
}
```

### Integration Tests

```csharp
[Fact]
[Category("Integration")]
public async Task Should_Create_User_In_Database()
{
    // Arrange
    var createRequest = new CreateUserRequest
    {
        Username = "integration-test-user",
        Email = "test@example.com"
    };

    // Act
    var response = await _client.POSTAsync("/api/v1/users", createRequest);

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.Created);
    var user = await response.Content.ReadFromJsonAsync<UserResponse>();
    user.Username.Should().Be(createRequest.Username);
}
```

### Test Coverage

We aim for >80% code coverage. Run coverage reports:

```bash
# Generate coverage report
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=lcov /p:CoverletOutput=./coverage.lcov

# View HTML report
dotnet tool install -g coverlet.console
coverlet ./bin/Debug/net9.0/Kundera.dll --target "dotnet" --targetargs "test --no-build" --format lcov --output "./coverage.lcov"
```

## 📚 Documentation

### API Documentation

- Use XML comments for public APIs
- Include parameter descriptions and return types
- Add examples for complex operations

```csharp
/// <summary>
/// Creates a new user account.
/// </summary>
/// <param name="request">The user creation request.</param>
/// <param name="ct">Cancellation token.</param>
/// <returns>The created user information.</returns>
/// <exception cref="ValidationException">Thrown when request validation fails.</exception>
public async Task<UserResponse> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default)
```

### README Updates

- Update README.md for new features
- Add examples to the documentation
- Update API examples when endpoints change

### CHANGELOG

We maintain a CHANGELOG.md file following [Keep a Changelog](https://keepachangelog.com/) format:

```markdown
## [1.2.0] - 2024-01-15

### Added
- User profile picture upload feature
- Bulk user import functionality

### Changed
- Improved password hashing performance

### Fixed
- Race condition in session management
```

## 🔄 Submitting Changes

### Pull Request Process

1. **Ensure tests pass** and coverage meets requirements
2. **Update documentation** if needed
3. **Squash commits** into logical units
4. **Write clear commit messages**

### PR Template

```markdown
## Description
Brief description of the changes made.

## Type of Change
- [ ] Bug fix (non-breaking change)
- [ ] New feature (non-breaking change)
- [ ] Breaking change
- [ ] Documentation update

## Testing
- [ ] Unit tests added/updated
- [ ] Integration tests added/updated
- [ ] Manual testing performed

## Related Issues
Closes #123, #124

## Checklist
- [ ] Code follows style guidelines
- [ ] Tests pass locally
- [ ] Documentation updated
- [ ] CHANGELOG updated
```

### Code Review Process

- At least one maintainer must approve
- All CI checks must pass
- Conflicts must be resolved before merge
- Squash merge is preferred for clean history

## 🐛 Reporting Issues

### Bug Reports

When reporting bugs, please include:

1. **Clear title** describing the issue
2. **Steps to reproduce** the problem
3. **Expected behavior** vs actual behavior
4. **Environment details** (OS, .NET version, etc.)
5. **Stack traces** or error messages
6. **Screenshots** if applicable

### Feature Requests

For feature requests, provide:

1. **Clear description** of the proposed feature
2. **Use case** and why it's needed
3. **Implementation ideas** if you have them
4. **Alternatives considered**

### Security Issues

For security-related issues:

- **DO NOT** create public GitHub issues
- Email security@your-org.com directly
- Include detailed reproduction steps
- Allow time for proper assessment and fix

## 🎯 Areas for Contribution

### High Priority
- [ ] Performance optimizations
- [ ] Additional database providers
- [ ] Enhanced caching strategies
- [ ] Improved error handling

### Medium Priority
- [ ] Additional client SDKs
- [ ] Monitoring and metrics enhancements
- [ ] Documentation improvements
- [ ] Integration tests

### Good First Issues
- [ ] Code cleanup and refactoring
- [ ] Documentation updates
- [ ] Unit test coverage improvements
- [ ] Example applications

## 📞 Getting Help

- **GitHub Discussions**: General questions and community support
- **GitHub Issues**: Bug reports and feature requests
- **Discord**: Real-time community chat
- **Documentation**: Comprehensive guides and API references

## 🙏 Recognition

Contributors are recognized in:
- CHANGELOG.md for significant changes
- GitHub's contributor insights
- Release notes and announcements

Thank you for contributing to Kundera! 🎉
