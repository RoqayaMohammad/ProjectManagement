# &#x20;Project Management API

A clean, production-grade **ASP.NET Core 9** REST API for managing projects and tasks — built with Clean Architecture, CQRS, MediatR, Entity Framework Core, and JWT authentication.

\---

## &#x20;Architecture Overview

The solution follows **Clean Architecture** with strict layer separation:

```
ProjectManagement/
├── src/
│   ├── ProjectManagement.Domain          # Entities, Enums, Repository Interfaces
│   ├── ProjectManagement.Application     # CQRS Commands/Queries, DTOs, Validators
│   ├── ProjectManagement.Infrastructure  # EF Core, Repositories, JWT Service
│   └── ProjectManagement.API             # Controllers, Middleware, DI Composition Root
└── tests/
    └── ProjectManagement.Tests           # xUnit unit tests with Moq
```

### Dependency Flow

```
API → Application → Domain
Infrastructure → Application → Domain
```

The Domain layer has **zero dependencies**. Infrastructure and API depend on Application abstractions (not concretions).

\---

## &#x20;Features

|Category|What's Included|
|-|-|
|**Architecture**|Clean Architecture, CQRS, Repository Pattern, Unit of Work|
|**Auth**|JWT Bearer tokens, BCrypt password hashing, role claims|
|**Patterns**|MediatR pipeline, FluentValidation pipeline behavior|
|**API**|RESTful design, versioned routes (`/api/v1/`), proper HTTP verbs|
|**Error Handling**|Global exception middleware, typed exceptions, problem details|
|**Response**|Generic `ApiResponse<T>` wrapper on all endpoints|
|**Database**|EF Core 9, SQL Server, code-first migrations, cascade deletes|
|**Docs**|Swagger UI, JWT auth in Swagger|
|**Testing**|xUnit + Moq + FluentAssertions unit tests|
|**Docker**|Dockerfile + docker-compose with SQL Server|

\---

## &#x20; Database Migrations

Migrations live in `src/ProjectManagement.Infrastructure/Migrations/


# Add a new migration
dotnet ef migrations add <MigrationName> \\
  --project src/ProjectManagement.Infrastructure \\
  --startup-project src/ProjectManagement.API

# Apply migrations
dotnet ef database update \\
  --project src/ProjectManagement.Infrastructure \\
  --startup-project src/ProjectManagement.API
```



\---

## &#x20;Authentication Flow

1. **Register** → `POST /api/v1/auth/register`
2. **Login** → `POST /api/v1/auth/login` → returns `{ data: { token: "..." } }`
3. **Use token** → Add header `Authorization: Bearer <token>` to all protected requests

JWT tokens expire after **24 hours** (configurable via `JwtSettings:ExpiryHours`).

\---

## 📡 API Endpoints

### Auth

|Method|Endpoint|Description|
|-|-|-|
|`POST`|`/api/v1/auth/register`|Register new user|
|`POST`|`/api/v1/auth/login`|Login, receive JWT|

### Projects (🔒 Authenticated)

|Method|Endpoint|Description|
|-|-|-|
|`GET`|`/api/v1/projects`|Get all your projects|
|`GET`|`/api/v1/projects/{id}`|Get project by ID|
|`POST`|`/api/v1/projects`|Create project|
|`PUT`|`/api/v1/projects/{id}`|Update project|
|`DELETE`|`/api/v1/projects/{id}`|Delete project + tasks|

### Tasks (🔒 Authenticated)

|Method|Endpoint|Description|
|-|-|-|
|`GET`|`/api/v1/projects/{projectId}/tasks`|List tasks in project|
|`POST`|`/api/v1/projects/{projectId}/tasks`|Create task|
|`PUT`|`/api/v1/tasks/{taskId}`|Update task fully|
|`PATCH`|`/api/v1/tasks/{taskId}/status`|Update task status only|
|`DELETE`|`/api/v1/tasks/{taskId}`|Delete task|

### Enums

**TaskStatus:** `0=Todo`, `1=InProgress`, `2=Done`, `3=Cancelled`  
**TaskPriority:** `0=Low`, `1=Medium`, `2=High`, `3=Critical`

\---

## &#x20;Response Format

All endpoints return:

```json
{
  "success": true,
  "message": "Success",
  "data": { ... },
  "errors": null
}
```

Errors:

```json
{
  "success": false,
  "message": "Validation failed.",
  "errors": \["Name is required.", "Email must be valid."]
}
```

\---

## &#x20;Running Tests

```bash
dotnet test tests/ProjectManagement.Tests
```

Tests cover:

* Register: new email ✅, duplicate email ❌
* Login: valid credentials ✅, wrong password ❌, unknown user ❌
* Projects: create ✅, delete own ✅, delete other's ❌, not found ❌

\---

## ⚙️ Configuration

|Key|Default|Description|
|-|-|-|
|`ConnectionStrings:DefaultConnection`|SQL Server local|Database connection|
|`JwtSettings:SecretKey`|`YourSuperSecret...`|**Change in production!**|
|`JwtSettings:Issuer`|`ProjectManagementAPI`|JWT issuer|
|`JwtSettings:Audience`|`ProjectManagementClients`|JWT audience|
|`JwtSettings:ExpiryHours`|`24`|Token lifetime|

\---

## &#x20;Docker Details

```yaml
# Two services:
# - api:       ASP.NET Core app on port 5000
# - sqlserver: SQL Server 2022 Express on port 1433
docker-compose up --build    # Start everything
docker-compose down -v       # Stop and remove volumes
```

\---

## &#x20;Design Decisions

* **CQRS via MediatR** — Commands mutate state, Queries read state. Each use-case is a self-contained class, easy to test and extend.
* **Unit of Work + Repository** — Keeps EF Core behind abstractions; domain layer has no EF dependency.
* **Pipeline Behaviors** — FluentValidation runs automatically before every command handler via MediatR pipeline. No manual validation calls needed.
* **Generic ApiResponse<T>** — Consistent envelope means consumers always know what to expect.
* **Global Exception Middleware** — All exception types are mapped to HTTP status codes in one place, keeping controllers clean.
* **Ownership checks** — Every project/task mutation verifies `OwnerId == currentUserId`, preventing cross-user data access.

\---

## 

