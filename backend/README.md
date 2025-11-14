# Mua Chung Khum - Backend API

.NET 8 Minimal API với Clean Architecture.

## Quick Start

```bash
# Restore packages
dotnet restore

# Update database
dotnet ef database update --project MuaChungKhum.Data

# Run API
cd MuaChungKhum.API
dotnet run
```

API: http://localhost:5000
Swagger: http://localhost:5000/swagger

## Project Structure

- **MuaChungKhum.API** - Web API, endpoints, authentication
- **MuaChungKhum.Core** - Domain entities, interfaces
- **MuaChungKhum.Data** - EF Core, DbContext, migrations
- **MuaChungKhum.Services** - Business logic

## Entity Framework Commands

```bash
# Create migration
dotnet ef migrations add MigrationName --project MuaChungKhum.Data --startup-project MuaChungKhum.API

# Update database
dotnet ef database update --project MuaChungKhum.Data --startup-project MuaChungKhum.API

# Remove last migration
dotnet ef migrations remove --project MuaChungKhum.Data --startup-project MuaChungKhum.API
```
