# MSFD Dependency Injection

ASP.NET Core 9.0 Minimal API demonstrating dependency injection patterns, service lifetimes, and middleware pipeline behavior for the Microsoft Full Stack Developer certification.

## Quick Start

```bash
dotnet watch run
# Navigate to http://localhost:5000
# Check console output for service instance tracking
```

## Features

✅ **Service Lifetime Management** - Singleton, Scoped, and Transient patterns  
✅ **Middleware Pipeline** - Three-layer middleware demonstration  
✅ **Console Logging** - Service instance ID tracking  
✅ **Dependency Injection** - Constructor and method injection  
✅ **Hot Reload Development** - Real-time code changes  
✅ **Educational Design** - Clear service lifetime visualization  

**Tech Stack:** ASP.NET Core 9.0 • C# • Dependency Injection • Minimal APIs • Hot Reload

## Service Lifetimes

| Lifetime | Behavior | Instance Count | Use Case |
|----------|----------|----------------|----------|
| **Singleton** | One instance per application | 1 | Stateless services, configuration |
| **Scoped** | One instance per request | Per request | Entity Framework contexts |
| **Transient** | New instance every time | Multiple | Lightweight, stateless operations |

## Application Flow

```
Request → First Middleware → Second Middleware → Third Middleware → Endpoint → Response
    ↓           ↓                ↓                 ↓               ↓
Service ID: XXXXXX (depends on lifetime configuration)
```

## Service Lifetime Patterns Demonstrated

```csharp
// Singleton - Same instance across all requests and components
builder.Services.AddSingleton<IMyService, MyService>();

// Scoped - Same instance within a single request
builder.Services.AddScoped<IMyService, MyService>();

// Transient - New instance every time service is requested
builder.Services.AddTransient<IMyService, MyService>();
```

## Middleware Pipeline

The application demonstrates a three-layer middleware pipeline where each middleware:
- Requests an `IMyService` instance from DI container
- Logs a message with unique service ID
- Passes control to the next middleware

```csharp
app.Use(async (context, next) =>
{
    var myService = context.RequestServices.GetRequiredService<IMyService>();
    myService.LogCreation("First Middleware.");
    await next.Invoke();
});
```

## Console Output Examples

### Singleton Lifetime
```
 First Middleware. - Service ID: 123456
 Second Middleware. - Service ID: 123456
 Third Middleware. - Service ID: 123456
 Creating a new request... - Service ID: 123456
```

### Scoped Lifetime (per request)
```
Request 1:
 First Middleware. - Service ID: 123456
 Second Middleware. - Service ID: 123456
 Third Middleware. - Service ID: 123456
 Creating a new request... - Service ID: 123456

Request 2:
 First Middleware. - Service ID: 789012
 Second Middleware. - Service ID: 789012
 Third Middleware. - Service ID: 789012
 Creating a new request... - Service ID: 789012
```

### Transient Lifetime
```
 First Middleware. - Service ID: 123456
 Second Middleware. - Service ID: 789012
 Third Middleware. - Service ID: 345678
 Creating a new request... - Service ID: 901234
```

## Learning Objectives

- **Dependency Injection Fundamentals**: Understanding service registration, resolution, and lifetime management
- **Middleware Pipeline**: How ASP.NET Core processes requests through middleware components
- **Service Lifetimes**: Practical differences between Singleton, Scoped, and Transient patterns
- **MSFD Certification**: Demonstrates ASP.NET Core competencies for Microsoft Full Stack Developer track

## Project Structure

```
MSFD_DependencyInjection/
├── Program.cs                 # Main application with DI configuration
├── appsettings.json          # Application configuration
├── appsettings.Development.json
├── MSFD_DependencyInjection.csproj
├── MSFD_DependencyInjection.http  # HTTP test requests
├── request.http              # Additional test endpoints
└── README.md                 # This file
```

## Testing the Application

1. **Start the application**: `dotnet watch run`
2. **Make requests**: Navigate to `http://localhost:5000` or use the provided `.http` files
3. **Observe console output**: Watch how service IDs change based on configured lifetime
4. **Switch lifetimes**: Uncomment different service registrations in `Program.cs`
5. **Compare behaviors**: Notice the difference in service instance creation

## Key Concepts Demonstrated

- **Constructor Injection**: Services injected into middleware and endpoints
- **Service Registration**: Different lifetime patterns in DI container
- **Service Resolution**: How ASP.NET Core resolves dependencies
- **Instance Tracking**: Unique IDs show when new instances are created
- **Request Pipeline**: How middleware components interact with services

---
* .NET ASP.NET Core C# Application built for the Microsoft Back-End Development with .NET course as part of the Full-Stack Certification track. This Dependency Injection application showcases fundamental dependency injection concepts / patterns, service lifetime management and middleware pipeline behavior in modern ASP.NET Core applications - essential skills for full-stack software developers.