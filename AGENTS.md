# AGENTS.md — SpongeBot

## Project overview

.NET 10 C# solution — GitHub bot with an ASP.NET Core MVC admin panel. PostgreSQL backend via EF Core. Solution file: `SpongeBot.sln` (root). All project files live under `SpongeBot/`.

## Architecture (layered)

| Layer | Directory | Notes |
|-------|-----------|-------|
| **Web (entrypoint)** | `SpongeBot/Admin/SpongeBot.Admin.Web/` | ASP.NET Core MVC, cookie auth, kebab-case routes |
| **Admin services** | `SpongeBot/Admin/SpongeBot.Admin.Services*/` | Business logic + contracts + tests |
| **Admin repositories** | `SpongeBot/Admin/SpongeBot.Admin.Repositories*/` | Data access + contracts + tests |
| **Admin entities** | `SpongeBot/Admin/SpongeBot.Admin.Entities*/` | Domain models + EF configurations |
| **Admin verifiers** | `SpongeBot/Admin/SpongeBot.Admin.Verifiers*/` | Approval/verification logic |
| **Data access** | `SpongeBot/DataAccess/SpongeBot.Context*/` | EF Core DbContext, migrations, contracts, tests |
| **Common** | `SpongeBot/Common/SpongeBot.Common.*/` | Shared core, repositories, MVC extensions |

## Developer commands

```bash

# Build
dotnet build

# Run all tests
dotnet test SpongeBot.sln 2>&1

# Run a single test project
dotnet test SpongeBot/Admin/SpongeBot.Admin.Services.Tests

# Run a single test (filter by fully-qualified name)
dotnet test --filter "FullyQualifiedName~GroupServiceTests"

# Run the web app
dotnet run --project SpongeBot/Admin/SpongeBot.Admin.Web
```

CI (Drone): `cd SpongeBot && dotnet test` — runs on every push.

## Database

- **Provider:** PostgreSQL via `Npgsql.EntityFrameworkCore.PostgreSQL`
- **Connection string:** `appsettings.json` → `ConnectionStrings.SpongeBotConnection`
- **Default credentials:** `postgres / Qwerty123456!`, database `spongebot`
- **Migrations:** run automatically on startup in Development mode, or via CLI:
  ```bash
  dotnet run --project Admin/SpongeBot.Admin.Web -- --migrate-database
  ```

## Build & code style

- **SDK:** pinned in `global.json` (10.0.202, rollForward latestPatch)
- **Target:** `net10.0`, `LangVersion=latest`
- **Warnings as errors:** `TreatWarningsAsErrors=true`
- **Central package management:** `Directory.Packages.props` — do NOT add version numbers to individual `.csproj` files
- **Nullability:** enabled (CS8600/CS8603 = warning)
- **Naming conventions** (enforced as errors):
  - Private/internal fields → `camelCase`
  - Public/static/const fields → `PascalCase`
  - Properties → `PascalCase`
- **Style:** `var` everywhere, object/collection initializers preferred, expression-bodied members for properties/accessors
- **Line length:** 150 max
- **Line endings:** LF (`.gitattributes` + `.editorconfig`)

## Testing

- **Framework:** xUnit + FluentAssertions + Moq (for repositories only)
- **Test projects:** `*.Tests` suffix, auto-included test packages via `Directory.Build.props`
- **Key pattern:** Service & repository tests inherit `SpongeBotContextInMemory` (in-memory EF Core). Service tests use real repositories (no Moq). Use `TestEntityProvider.Shared.Create<T>()` for test data.
- **Approval tests:** Verify.Xunit — `.received.*` files are gitignored
- **Test docs:** see `LLM/` directory for detailed patterns per test type
- **Custom skill:** `.agents/skills/unit-tests-writing/` — classifies test type and points to LLM docs

## Web app specifics

- Cookie authentication (`UserLoginCookie`), login at `/Admin/Login`
- Default admin credentials in `appsettings.json`: `admin / Qwerty123456!`
- Routes use kebab-case convention (`KebabCaseRouteTransformer`)
- AutoMapper profiles in `Admin/SpongeBot.Admin.Web/AutoMapper/`

## Gotchas

- Always `cd SpongeBot` before running `dotnet` commands — shared props/packages live there
- Do not commit `.received.*` files from approval tests
- When adding packages, update `Directory.Packages.props`, not individual projects
- EF Core migrations are auto-applied in dev; be careful with production databases
