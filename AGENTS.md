# GitHub Bot App - Agent Instructions

## Project Overview
- .NET 10.0 application with modular architecture
- Multi-project solution with separation of concerns (Admin, Common, DataAccess modules)
- PostgreSQL database backend
- ASP.NET Core MVC web application
- Entity Framework Core for data access
- CI/CD via Drone with automated testing

## Development Commands

### Running the Application
```bash
# Navigate to the SpongeBot directory and run the main web project
cd SpongeBot
dotnet run --project Admin/SpongeBot.Admin.Web/SpongeBot.Admin.Web.csproj
```

### Testing
```bash
# Run all tests
cd SpongeBot
dotnet test

# Run specific test project
dotnet test Admin/SpongeBot.Admin.Services.Tests/SpongeBot.Admin.Services.Tests.csproj
dotnet test Admin/SpongeBot.Admin.Repositories.Tests/SpongeBot.Admin.Repositories.Tests.csproj
dotnet test DataAccess/SpongeBot.Context.Tests/SpongeBot.Context.Tests.csproj
```

### Database Migrations
```bash
# Apply migrations
cd SpongeBot
dotnet run --project Admin/SpongeBot.Admin.Web/SpongeBot.Admin.Web.csproj -- --migrate-database

# Add new migration (use the context factory)
cd SpongeBot
dotnet ef migrations add MigrationName --project DataAccess/SpongeBot.Context/SpongeBot.Context.csproj --startup-project Admin/SpongeBot.Admin.Web/SpongeBot.Admin.Web.csproj
```

### Building
```bash
# Build entire solution
cd SpongeBot
dotnet build

# Publish the application
dotnet publish Admin/SpongeBot.Admin.Web/SpongeBot.Admin.Web.csproj -c Release -o ./publish
```

## Architecture Notes
- Target Framework: net10.0 (Note: This appears to be a preview/development version)
- Uses centralized package management via Directory.Packages.props
- Authentication implemented with Cookie-based auth
- Routing uses kebab-case transformation
- Repository pattern implemented with dependency injection
- AutoMapper for object mapping
- FluentValidation for input validation
- Serilog for logging
- Swagger/OpenAPI documentation integrated

## Key Directories
- `SpongeBot/Admin/` - Main admin module with web interface
- `SpongeBot/Common/` - Shared libraries and common functionality
- `SpongeBot/DataAccess/` - Data access layer and Entity Framework models
- `SpongeBot.Admin.Web` - Main web application entry point

## Testing Structure
- xUnit for unit testing
- Moq for mocking dependencies
- FluentAssertions for assertion statements
- Integration tests for service layers

## Development Conventions
- Russian comments are used in some parts of the codebase
- CRLF line endings for Windows developers (configure git accordingly)
- TargetFramework net10.0 (ensure .NET 10.0 SDK is installed)
- Treat warnings as errors enabled
- Code analyzers included for quality checks