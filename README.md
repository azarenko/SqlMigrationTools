# SqlMigrationTools

A simple ASP.NET Core Web API with Entity Framework Core, used to exercise and
validate **backwards-compatible EF Core migrations** (the expand/contract pattern
used for zero-downtime deployments).

## Project layout

```
SqlMigrationTools.sln
src/SqlMigrationApi/
  Controllers/ProductsController.cs   # CRUD API over the Product entity
  Data/AppDbContext.cs                # EF Core DbContext
  Models/Product.cs                   # Entity model
  Migrations/                         # EF Core migrations
  appsettings.json                    # DefaultConnection connection string
```

- Target framework: `net10.0`
- EF Core provider: SQL Server (`Microsoft.EntityFrameworkCore.SqlServer`)
- Default connection: LocalDB database `SqlMigrationApi`

## Prerequisites

- .NET 10 SDK
- `dotnet-ef` 10.x global tool:
  ```pwsh
  dotnet tool update --global dotnet-ef --version 10.0.10
  ```
- SQL Server LocalDB (or update `ConnectionStrings:DefaultConnection` in
  `src/SqlMigrationApi/appsettings.json` to point at another instance).

## Run the API

```pwsh
cd src/SqlMigrationApi
dotnet ef database update   # apply migrations to the database
dotnet run
```

The OpenAPI document is served at `/openapi/v1.json` in Development.

## Backwards-compatible migration workflow

The goal is to confirm that a **new** schema migration can be applied while the
**previous** version of the application is still running (expand/contract). All
commands below are run from `src/SqlMigrationApi`.

### 1. Add a new migration

Make only additive, nullable, or defaulted changes in the expand phase (add
columns/tables, never drop or rename in the same release):

```pwsh
dotnet ef migrations add <Name>
```

### 2. Generate an idempotent SQL script

Produce a script that is safe to run regardless of the current schema state.
This is what you review and apply during a deployment:

```pwsh
dotnet ef migrations script --idempotent --output migrate.sql
```

### 3. Generate a script for a specific range

To review exactly what a single migration does (from the last shipped migration
to the new one):

```pwsh
dotnet ef migrations script <FromMigration> <ToMigration> --output delta.sql
```

### 4. Test backwards compatibility

1. Apply the **new** migration to a copy of the database.
2. Run the **previous** build of the API against that migrated database.
3. Verify the old build still reads and writes successfully (no missing columns,
   no NOT NULL columns without defaults, no renamed/removed members it depends on).

### 5. Contract phase (next release)

Only after every running instance has been upgraded, ship a follow-up migration
that removes the now-unused columns/constraints.

## Useful EF commands

```pwsh
dotnet ef migrations list        # show applied/pending migrations
dotnet ef migrations remove      # remove the last (unapplied) migration
dotnet ef database update <Name> # migrate up or down to a target migration
```
