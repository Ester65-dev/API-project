# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

The solution file is `MyWebApi.slnx` (the new XML solution format), and everything targets .NET 10.

```bash
dotnet build MyWebApi.slnx                                  # build all projects
dotnet run --project MyWebApi                               # "http" profile, ASPNETCORE_ENVIRONMENT=Development, http://localhost:5175
dotnet run --project MyWebApi --launch-profile https        # ASPNETCORE_ENVIRONMENT=shop, https://localhost:7065
```

- Swagger UI is at `/swagger`, and the OpenAPI document is at `/openapi/v1.json`. Both are only enabled when the environment is `Development` or `shop`.
- The static front-end pages are in `MyWebApi/wwwroot` (`home.html`, `UserDetails.html`, plus their JS files).
- Tests live in `Tests/` (xUnit + Moq). Run all: `dotnet test Tests/Tests.csproj`. Run one class or test: `dotnet test Tests/Tests.csproj --filter "FullyQualifiedName~UserRepositoryTests"` (or `~UserRepositoryTests.Login_WrongPassword_ReturnsNull`).
  - `Tests/Repositories/Unit` mocks `estyUsersContext` with MockQueryable. `Tests/Repositories/Integration` runs the real repositories against an EF Core InMemory database (`Tests/TestData/TestDatabase.cs`), a fresh one per test.
  - Services, controllers and the AutoMapper profile have unit tests only. Shared sample data is in `Tests/TestData/TestEntities.cs`, and controller and mapping tests use the real `Mapping` profile (`TestMapper`).
- There is no linter.
- `WebApi.csproj` at the repo root is a leftover stub. It is not in the solution, so build the solution or `MyWebApi/` rather than the root folder.

## Architecture

This is a layered ASP.NET Core Web API for a shop: users, products, categories and orders. Each layer is its own project, and they depend in one direction:

```
MyWebApi (controllers, DI, config) → Service → Repositorys → Entities
                                     Service → DTO
```

- **Entities**: EF Core entity classes in the `Entities.Models` namespace. They are scaffolded "database-first" with EF Core Power Tools (`efpt.config.json`, fluent API only). There are no EF migrations: the SQL Server database `estyUsers` is the source of truth.
- **Repositorys**: holds `estyUsersContext`, the auto-generated DbContext. Note that it is declared in the `Entities.Models` namespace even though it lives in this project. This layer also has one repository plus interface per aggregate, which do the EF queries. Navigation properties are loaded explicitly with `.Include` (for example Product→Category and OrderItem→Product), because the AutoMapper profiles depend on them.
- **Service**: thin services over the repositories. The real business logic here is small: `OrderService` sets `OrderDate`, and `passServise` scores password strength with zxcvbn. `Service/Mapping.cs` is the single AutoMapper `Profile` for the whole app.
- **DTO**: C# `record` types (for example `ProductDTOGet`, `UserDtoRegister`, `OrderDTOCreate`). Records have positional constructors, so mappings for derived fields must use `ForCtorParam`, not `ForMember`. See how `CategoryName` and `ProductName` are mapped in `Mapping.cs`.
- **MyWebApi**: controllers on `api/[controller]` take services and `IMapper` through DI. They map entities to DTOs themselves; services return entities, not DTOs. Every service and repository is registered as `AddTransient` in `Program.cs`, so a new service or repository has to be registered there by hand.

Conventions and details that are easy to miss:
- JSON number handling is `JsonNumberHandling.Strict`, so numbers sent as strings are rejected.
- The password-strength threshold is the `passwordStrong` config value. Registration and update return 400 when the zxcvbn score is `<=` that value.
- Login (`POST api/Users/login`) maps `UserDtoLogin` to the `loguser` entity and compares the password as plain text in `UserRepository`.
- Product listing (`GET api/Product`) pages with `position` (1-based page number) and `skip` (page size), and returns `ProductsPageDTO(Items, TotalCount)`.
- Logging uses NLog (`MyWebApi/nlog.config`). It writes JSON logs to `m:\temp\logger-<date>.json` and sends Error-level and higher by email.
- The connection string is named `shop` in `appsettings*.json` and points to a SQL Server instance with Windows auth (`SRV2\PUPILS`).
- Several names are misspelled in the code (`Repositorys`, `passServise`, `IpassServise`, `UsreServices.cs`). Keep the existing names when referencing or extending them.
