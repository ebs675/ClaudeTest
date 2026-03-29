# eRecipe — Claude Code Context

## Project Overview

A .NET 10 Blazor web application with Interactive WebAssembly as the primary render mode. Interactive Server rendering is also supported for individual components. The backend is an ASP.NET Core controller-based API with Entity Framework Core (code-first) and a MySQL database.

## Solution Structure

| Project | Type | Purpose |
|---|---|---|
| `eRecipe.Server` | ASP.NET Core Web | Host, Blazor SSR/WASM, controller API |
| `eRecipe.Client` | Blazor WebAssembly | Interactive WASM components and pages |
| `eRecipe.Core` | Class Library | Application logic and domain services |
| `eRecipe.DataAccess` | Class Library | EF Core DbContext, models, repositories, migrations |
| `eRecipe.Shared` | Class Library | DTOs and types shared across all projects |

## Key Architectural Decisions

- **Render modes**: Default is `@rendermode InteractiveWebAssembly`. Use `@rendermode InteractiveServer` on specific components that need server-side interactivity.
- **Service registration**: Class libraries expose extension methods (`AddDataAccess`, `AddCore`) called from `eRecipe.Server/Program.cs`. Add new library registrations via extension methods — never register them directly in Program.cs.
- **EF Migrations**: Run migrations from the solution root targeting the `eRecipe.DataAccess` project:
  ```
  dotnet ef migrations add <MigrationName> --project eRecipe.DataAccess --startup-project eRecipe.Server
  dotnet ef database update --project eRecipe.DataAccess --startup-project eRecipe.Server
  ```
- **API Controllers**: Place controllers in `eRecipe.Server/Controllers/`. The API is mapped via `app.MapControllers()`.
- **Connection string**: Configured in `eRecipe.Server/appsettings.json` under `ConnectionStrings:DefaultConnection`. Use `appsettings.Development.json` for local dev overrides (not committed).

## Technology Stack

- .NET 10 / C#
- Blazor Web App (WebAssembly + Server interactivity)
- ASP.NET Core Controllers
- Entity Framework Core 9.x
- Pomelo.EntityFrameworkCore.MySql 9.x
- MySQL
