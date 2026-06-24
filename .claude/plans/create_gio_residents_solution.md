# Plan — Scaffold the `Gio.Residents` .NET 8 backend solution

## Goal

Create the .NET 8 backend that serves the residents domain into the **existing empty `apis/` folder**. The solution is a single host that registers one feature slice (`Residents`) built as a layered set of Minimal-API projects: **Model → Interfaces → Repository → Services → Api**, composed by a thin **Host**.

The API is backed by the **PostgreSQL** database already defined in `db/gio.residents.database/` (snake_case tables, identity PK, seeded `resident_types`).

> This document is a scaffold specification, not the code. Build it in the order given in [§9 Build sequence](#9-build-sequence).

---

## 1. Decisions baked into this plan

| #   | Decision                                                                                                                                                                                                                                     | Rationale                                                                                                                                                      |
| --- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| D1  | **`IResidentsRepository` + `IResidentsConnectionFactory` + `IResidentsUnitOfWork` live in the Repository project.** `Gio.Residents.Services` references `Gio.Residents.Repositories.PostgresSql` directly to consume `IResidentsRepository`. | Confirmed with author. The `Interfaces` project holds only the service abstraction (`IResidentsService`) so the **Api** never touches the repository directly. |
| D2  | **One shared `ResidentModel`** is used for both request bodies and responses. No separate `CreateResidentRequest`/`UpdateResidentRequest`.                                                                                                   | Confirmed with author. `Id` is ignored on create and taken from the route on update.                                                                           |
| D3  | Folder layout under `apis/` uses `hosts/` and `residents/` subfolders (the first structure in the original doc); the second "Solution Folder structure" block is superseded.                                                                 | Removes the contradiction between the two trees in the original.                                                                                               |
| D4  | Persistence is **PostgreSQL via RepoDB** (`RepoDb.PostgreSql` + Npgsql), Model↔Entity mapping via **AutoMapper**.                                                                                                                            | Matches the project name `*.Repositories.PostgresSql` and the Postgres-flavored SQL in `db/`.                                                                  |
| D5  | Added (not in original, low-risk, recommended): `apis/Gio.Residents.sln`, `apis/Directory.Build.props` for shared TFM/settings, and ProblemDetails-based error responses.                                                                    | Makes the solution buildable and consistent without changing the prescribed architecture.                                                                      |

---

## 2. Canonical folder layout

```
apis/
├── Gio.Residents.sln
├── Directory.Build.props                 # net8.0, Nullable, ImplicitUsings, shared version
├── hosts/
│   └── Gio.Residents.Host/               # SDK: Microsoft.NET.Sdk.Web  ← startup / composition root
│       ├── Extensions/
│       │   ├── ModelValidatorExtensions.cs
│       │   ├── ApiRoutingExtensions.cs
│       │   └── ApiServicesExtensions.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json  # ConnectionStrings:Residents
│       ├── Program.cs
│       └── Gio.Residents.Host.csproj
└── residents/
    ├── Gio.Residents.Model/              # SDK: Microsoft.NET.Sdk
    │   ├── Enums/ResidentType.cs
    │   └── ResidentModel.cs
    ├── Gio.Residents.Interfaces/         # SDK: Microsoft.NET.Sdk
    │   └── IResidentsService.cs
    ├── Gio.Residents.Repositories.PostgresSql/   # SDK: Microsoft.NET.Sdk
    │   ├── Entities/ResidentEntity.cs
    │   ├── Mappers/ResidentsMappingProfile.cs
    │   ├── Extensions/ServiceRegistrationExtension.cs
    │   ├── IResidentsConnectionFactory.cs
    │   ├── ResidentsConnectionFactory.cs
    │   ├── IResidentsUnitOfWork.cs
    │   ├── ResidentsUnitOfWork.cs
    │   ├── IResidentsRepository.cs
    │   └── ResidentsRepository.cs
    ├── Gio.Residents.Services/           # SDK: Microsoft.NET.Sdk
    │   ├── Extensions/ServiceRegistrationExtension.cs
    │   └── ResidentsService.cs
    └── Gio.Residents.Api/                # SDK: Microsoft.NET.Sdk
        ├── Extensions/
        │   ├── ResidentsBuilderOption.cs
        │   ├── ResidentsRoutesExtensions.cs
        │   └── ResidentsServicesExtensions.cs
        ├── Routers/ResidentsRouters.cs
        └── Endpoints/ResidentsEndpoint.cs   # IResidentsEndpoint + ResidentsEndpoint
```

---

## 3. Project dependency graph

Arrows = `<ProjectReference>`. The graph is acyclic; the Host is the only composition root.

```
Host ──► Api ──► Services ──► Repositories.PostgresSql ──► Model
          │         │                  ▲
          │         └──► Interfaces ───┘ (Interfaces ──► Model)
          ├──► Interfaces
          └──► Model
```

| Project                                  | References                                            | NuGet packages (purpose)                                                                                    |
| ---------------------------------------- | ----------------------------------------------------- | ----------------------------------------------------------------------------------------------------------- |
| `Gio.Residents.Model`                    | —                                                     | —                                                                                                           |
| `Gio.Residents.Interfaces`               | Model                                                 | —                                                                                                           |
| `Gio.Residents.Repositories.PostgresSql` | Model                                                 | `RepoDb.PostgreSql` (Postgres data access), `AutoMapper` (+ DI extension if the installed version needs it) |
| `Gio.Residents.Services`                 | Interfaces, Repositories.PostgresSql, Model           | —                                                                                                           |
| `Gio.Residents.Api`                      | Services, Repositories.PostgresSql, Interfaces, Model | —                                                                                                           |
| `Gio.Residents.Host`                     | Api                                                   | `Swashbuckle.AspNetCore` (Swagger), `FluentValidation` (model validation)                                   |

> Per **D1**, `Services` and `Api` reference the concrete Repository assembly. Only the **Host** and **Api** assemble DI; everything below stays unaware of ASP.NET.

---

## 4. Data contract (derived from `db/`)

The shape is dictated by the existing tables. Source of truth:

```sql
resident_types (id SMALLINT PK, name VARCHAR(50))           -- seeded: 1=Home, 2=Department
residents      (id INTEGER IDENTITY PK, name VARCHAR(100), type_id SMALLINT FK→resident_types.id)
```

**`ResidentType` enum** (`Gio.Residents.Model/Enums`) — values must match the `resident_types` seed:

```csharp
public enum ResidentType : short { Home = 1, Department = 2 }
```

**`ResidentModel`** (`Gio.Residents.Model`) — the single request/response model (D2):

```csharp
public sealed class ResidentModel
{
    public int Id { get; set; }            // ignored on create; comes from route on update
    public string Name { get; set; } = string.Empty;
    public ResidentType Type { get; set; } // maps to residents.type_id
}
```

**`ResidentEntity`** (`Gio.Residents.Repositories.PostgresSql/Entities`) — RepoDB row mapping. Because Postgres columns are snake_case while properties are PascalCase, map the table and the mismatched column explicitly:

```csharp
[Map("residents")]
public sealed class ResidentEntity
{
    [Primary, Identity, Map("id")] public int Id { get; set; }
    [Map("name")]    public string Name { get; set; } = string.Empty;
    [Map("type_id")] public short TypeId { get; set; }
}
```

> `[Map]`/`[Primary]`/`[Identity]` are from `RepoDb.Attributes`. Equivalent class/property mapping can be done centrally in the RepoDB bootstrap (see §6) instead of attributes — pick one approach and be consistent.

---

## 5. Per-project specification

### 5.1 `Gio.Residents.Model`

- `Enums/ResidentType.cs` — enum above.
- `ResidentModel.cs` — model above.
- No dependencies, no behavior. This is the only type set exposed back to API callers.

### 5.2 `Gio.Residents.Interfaces`

- `IResidentsService.cs`:
  ```csharp
  public interface IResidentsService
  {
      Task<IEnumerable<ResidentModel>> GetAllAsync(CancellationToken ct = default);
      Task<ResidentModel?> GetAsync(int id, CancellationToken ct = default);
      Task<ResidentModel> CreateAsync(ResidentModel model, CancellationToken ct = default);
      Task<ResidentModel?> UpdateAsync(int id, ResidentModel model, CancellationToken ct = default);
      Task<bool> DeleteAsync(int id, CancellationToken ct = default);
  }
  ```
- Returns `null`/`false` for "not found" so the Api can translate to 404 without exceptions.

### 5.3 `Gio.Residents.Repositories.PostgresSql`

- `Entities/ResidentEntity.cs` — entity above.
- `Mappers/ResidentsMappingProfile.cs` — AutoMapper `Profile`: `ResidentModel ⇄ ResidentEntity`, mapping `Type` (enum) ⇄ `TypeId` (short) with an explicit cast both directions.
- `IResidentsConnectionFactory.cs` / `ResidentsConnectionFactory.cs` — opens an `NpgsqlConnection` from the connection string (supplied by the Api options, see §5.5). One method: `IDbConnection CreateConnection()`. **Registered as singleton** (factory is stateless).
- `IResidentsUnitOfWork.cs` / `ResidentsUnitOfWork.cs` — owns a per-request connection + transaction. Methods: `Begin()`, `Commit()`, `Rollback()`, exposes the active `IDbConnection`/`IDbTransaction`; `IDisposable`. Semantics: open + begin lazily, **commit only if every operation in the request succeeded, otherwise rollback**. **Registered as scoped.**
- `IResidentsRepository.cs` / `ResidentsRepository.cs` — implements the five CRUD methods using RepoDB on the unit-of-work connection/transaction; maps `ResidentEntity ⇄ ResidentModel` via AutoMapper so callers only ever see `ResidentModel`. **Registered as scoped.**
  ```csharp
  public interface IResidentsRepository
  {
      Task<IEnumerable<ResidentModel>> GetAllAsync(CancellationToken ct = default);
      Task<ResidentModel?> GetAsync(int id, CancellationToken ct = default);
      Task<ResidentModel> CreateAsync(ResidentModel model, CancellationToken ct = default);
      Task<ResidentModel?> UpdateAsync(int id, ResidentModel model, CancellationToken ct = default);
      Task<bool> DeleteAsync(int id, CancellationToken ct = default);
  }
  ```
- `Extensions/ServiceRegistrationExtension.cs` — `AddResidentsRepositories(this IServiceCollection, string connectionString)` registers: RepoDB global Postgres bootstrap (idempotent — see §6), `ResidentsMappingProfile`, `IResidentsConnectionFactory` (singleton), `IResidentsUnitOfWork` (scoped), `IResidentsRepository` (scoped).

### 5.4 `Gio.Residents.Services`

- `ResidentsService.cs` — implements `IResidentsService` (Interfaces) by delegating to `IResidentsRepository` (Repository). Holds business rules (e.g. validate `Type` is a defined enum value before persisting); no SQL here.
- `Extensions/ServiceRegistrationExtension.cs` — `AddResidentsServices(this IServiceCollection)` registers `IResidentsService → ResidentsService` (scoped). Does **not** register repositories (the Api extension orchestrates both, §5.5).

### 5.5 `Gio.Residents.Api`

- `Extensions/ResidentsBuilderOption.cs` — options object that supplies the **`ConnectionStrings:Residents`** value to the repository registration; bound from configuration. Consumed when wiring `AddResidentsRepositories`.
- `Extensions/ResidentsServicesExtensions.cs` — `AddResidents(this IServiceCollection, IConfiguration)`: reads `ResidentsBuilderOption`, then calls `AddResidentsServices()` + `AddResidentsRepositories(connectionString)`, and registers `IResidentsEndpoint → ResidentsEndpoint` (scoped).
- `Endpoints/ResidentsEndpoint.cs` — `IResidentsEndpoint` (mirrors the five methods, returning `IResult`) and `ResidentsEndpoint` implementing them via `IResidentsService`, using `TypedResults` (`Ok`, `Created`, `NotFound`, `NoContent`, `BadRequest`). The endpoint is the only layer that knows about HTTP results.
- `Routers/ResidentsRouters.cs` — static `MapResidentsRoutes(this IEndpointRouteBuilder)` creating a `MapGroup("/residents")` and binding:
  | Verb & route | Endpoint method |
  |---|---|
  | `GET /residents` | `GetAllAsync` |
  | `GET /residents/{id:int}` | `GetAsync` |
  | `POST /residents` | `CreateAsync` |
  | `PUT /residents/{id:int}` | `UpdateAsync` |
  | `DELETE /residents/{id:int}` | `DeleteAsync` |
- `Extensions/ResidentsRoutesExtensions.cs` — thin wrapper the Host calls to map this feature's routes (delegates to `ResidentsRouters`).

### 5.6 `Gio.Residents.Host`

- `Extensions/ApiServicesExtensions.cs` — `AddApiServices(this IServiceCollection, IConfiguration)` calls each feature's registration (`services.AddResidents(configuration)`). One line per feature added later.
- `Extensions/ApiRoutingExtensions.cs` — `MapApiRoutes(this WebApplication)` calls each feature's route mapping (`app.MapResidentsRoutes()`).
- `Extensions/ModelValidatorExtensions.cs` — `AddModelValidators(this IServiceCollection)` centralizes FluentValidation registration (e.g. `ResidentModelValidator`: `Name` required & ≤100 chars, `Type` a defined enum). Wire validation into the request pipeline (filter or explicit check in the endpoint).
- `appsettings.Development.json`:
  ```json
  {
    "ConnectionStrings": {
      "Residents": "Host=localhost;Port=5432;Database=*****;Username=****;Password=*****"
    }
  }
  ```
- `Program.cs` flow:
  1. `var builder = WebApplication.CreateBuilder(args);`
  2. `builder.Services.AddEndpointsApiExplorer().AddSwaggerGen();`
  3. `builder.Services.AddApiServices(builder.Configuration);`
  4. `builder.Services.AddModelValidators();`
  5. `builder.Services.AddProblemDetails();`
  6. `var app = builder.Build();`
  7. dev-only: `app.UseSwagger(); app.UseSwaggerUI();`
  8. `app.MapApiRoutes();`
  9. `app.Run();`

---

## 6. RepoDB / PostgreSQL notes

- Package: **`RepoDb.PostgreSql`** (pulls Npgsql). Global init is required once at startup and **must be idempotent** (guard with a static flag so repeated DI registration is safe):
  - `GlobalConfiguration.Setup().UsePostgreSql();` _(or `PostgreSqlBootstrap.Initialize();` depending on the installed RepoDB version — verify against the restored package)._
- Identifier casing: Postgres folds unquoted identifiers to lowercase, so map snake_case explicitly via the `[Map]` attributes in §4 **or** centrally with `ClassMapper`/`PropertyMapper` in the bootstrap. Do not rely on implicit PascalCase↔snake_case matching.
- Use the **`IResidentsUnitOfWork`** connection + transaction for every operation so a failed multi-step request rolls back atomically.

---

## 7. Configuration & shared build

`apis/Directory.Build.props`:

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <LangVersion>latest</LangVersion>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

- The connection string lives only in `appsettings*.json` under `ConnectionStrings:Residents` (already git-ignored variants exist; do not commit real credentials).

---

## 8. Solution composition (`apis/Gio.Residents.sln`)

Add all six projects with solution folders that mirror the disk layout (`hosts`, `residents`). Startup project = `Gio.Residents.Host`.

---

## 9. Build sequence

Bottom-up so each project compiles against already-built dependencies:

1. `dotnet new sln -n Gio.Residents` in `apis/`; add `Directory.Build.props`.
2. **Model** — enum + `ResidentModel`.
3. **Interfaces** — `IResidentsService` (ref Model).
4. **Repositories.PostgresSql** — entity, mapping profile, connection factory, unit of work, repository + interface, registration extension; add `RepoDb.PostgreSql` + `AutoMapper`.
5. **Services** — `ResidentsService` + registration extension (ref Interfaces, Repository, Model).
6. **Api** — endpoints, routers, route + service extensions, `ResidentsBuilderOption` (ref Services, Repository, Interfaces, Model).
7. **Host** — `Program.cs`, three Host extensions, appsettings; add `Swashbuckle.AspNetCore` + `FluentValidation`.
8. `dotnet sln add` every project; `dotnet build`.

---

## 10. Definition of done

- [ ] `dotnet build apis/Gio.Residents.sln` succeeds with no warnings (warnings-as-errors on).
- [ ] `dotnet run --project apis/hosts/Gio.Residents.Host` starts and serves Swagger UI in Development.
- [ ] Swagger lists exactly five `/residents` endpoints (GetAll, Get, Create, Update, Delete).
- [ ] Against the local Postgres DB, full CRUD round-trips: create returns `201` with the new `Id`; get/list reflect it; update mutates; delete returns `204`; unknown `id` returns `404`.
- [ ] No project below `Api` references ASP.NET; the **Api** never references the repository concretes through anything but DI registration; **Services** consumes `IResidentsRepository` (per D1).

---

## 11. Extending to a new feature later

To add feature `X` (e.g. `Events`): create the same five `Gio.X.*` projects under `apis/<x>/`, then add **one line each** to the Host's `ApiServicesExtensions` (`services.AddX(configuration)`) and `ApiRoutingExtensions` (`app.MapXRoutes()`). The Host stays a thin aggregator.
