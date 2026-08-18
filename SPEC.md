# Student Task Manager — SPEC

Summary
-------

This document translates `Requirements.md` into a concrete API and data specification for an ASP.NET Core Web API using EF Core and SQL Server.

Goals
-----

- REST API to manage students and their tasks.
- Use DTOs for all controller input/output.
- Controllers must not contain business logic or directly access `DbContext`.
- Use async APIs and dependency injection.
- Provide an OpenAPI/Swagger example.

API Surface
-----------

Base route: `/api`

Students

- GET `/api/students` — returns `200 OK` with list of `StudentDto`.
- GET `/api/students/{id}` — returns `200 OK` with `StudentDto` or `404 Not Found`.
- POST `/api/students` — create student. Accepts `CreateStudentRequestDto`, returns `201 Created` with `StudentDto` and `Location` header.

Tasks

- GET `/api/tasks` — returns `200 OK` with list of `TaskDto`.
- GET `/api/tasks/{id}` — returns `200 OK` with `TaskDto` or `404 Not Found`.
- POST `/api/tasks` — create task. Accepts `CreateTaskRequestDto`, returns `201 Created` with `TaskDto`.
- PUT `/api/tasks/{id}/complete` — mark task complete. Returns `204 No Content` on success, `404` if not found.
- DELETE `/api/tasks/{id}` — delete task. Returns `204 No Content` on success, `404` if not found.

HTTP Status Codes

- `200 OK` — successful GETs.
- `201 Created` — successful creates; return `Location` header to GET resource.
- `204 No Content` — successful delete or complete where no body is returned.
- `400 Bad Request` — validation errors.
- `404 Not Found` — resource not found.

JSON Error Shape
---------------

On validation or other client errors return `400` with:

{
  "errors": [ "message 1", "message 2" ]
}

Data Transfer Objects (DTOs)
---------------------------

StudentDto

- `id` (GUID)
- `name` (string)
- `email` (string)
- `createdAt` (ISO 8601 UTC)

CreateStudentRequestDto

- `name` (string) — required
- `email` (string) — required, must be valid email

TaskDto

- `id` (GUID)
- `title` (string)
- `description` (string | null)
- `dueDate` (ISO 8601 UTC)
- `isCompleted` (bool)
- `studentId` (GUID)
- `createdAt` (ISO 8601 UTC)

CreateTaskRequestDto

- `title` (string) — required, 3..100 chars
- `description` (string | null)
- `dueDate` (ISO 8601 UTC) — required
- `studentId` (GUID) — required; must reference existing student

Validation Rules
----------------

- Student `Name`: required, non-empty.
- Student `Email`: required, valid email format, unique (DB-enforced unique index).
- Task `Title`: required, length 3–100.
- Task `DueDate`: required; should be future or present (business decision — allow past dates only if needed).
- `StudentId` on task must refer to existing student; return `400` if client attempts to create a task for a non-existent student.

Data Model (EF Core)
---------------------

Entities (internal domain models)

- Student
  - `Id` (GUID, PK)
  - `Name` (string, required)
  - `Email` (string, required, unique)
  - `CreatedAt` (DateTimeOffset, required)
  - Navigation: `ICollection<Task>`

- Task
  - `Id` (GUID, PK)
  - `Title` (string, required)
  - `Description` (string, optional)
  - `DueDate` (DateTimeOffset, required)
  - `IsCompleted` (bool, required, default false)
  - `StudentId` (GUID, FK)
  - `CreatedAt` (DateTimeOffset, required)

EF Core Notes

- Use `HasIndex(s => s.Email).IsUnique()` for student email uniqueness.
- Configure cascade delete behavior intentionally (recommend: cascade delete tasks when student deleted only if desired).
- Use migrations (`dotnet ef migrations add Initial` / `dotnet ef database update`).

Dependency Injection & Configuration
-----------------------------------

- Register `DbContext` in `Program.cs`/`Startup.cs` using configuration-provided connection string (no secrets in source).
- Register application service interfaces (e.g., `IStudentService`, `ITaskService`) and their implementations.
- Controllers accept service interfaces via constructor injection.

OpenAPI / Swagger Example
-------------------------

Enable in `Program.cs`:

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// later
app.UseSwagger();
app.UseSwaggerUI();
```

Minimal OpenAPI fragment (YAML) for `POST /api/students`:

```yaml
openapi: 3.0.1
info:
  title: Student Task Manager API
  version: 1.0.0
paths:
  /api/students:
    post:
      summary: Create student
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/CreateStudentRequestDto'
      responses:
        '201':
          description: Created
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/StudentDto'
components:
  schemas:
    CreateStudentRequestDto:
      type: object
      required: [name, email]
      properties:
        name:
          type: string
        email:
          type: string
          format: email
    StudentDto:
      type: object
      properties:
        id:
          type: string
          format: uuid
        name:
          type: string
        email:
          type: string
          format: email
        createdAt:
          type: string
          format: date-time
```

Testing
-------

- Use `xUnit` with the standard Microsoft .NET testing stack.
- Integration tests: `Microsoft.AspNetCore.Mvc.Testing` and `Microsoft.Data.Sqlite` in-memory for EF Core, or `SqlServer` test container if preferred.
- Unit tests: test validation rules and service logic.

Required automated tests (mapping to requirements)
------------------------------------------------

1. Creating a valid student — assert `201 Created` and returned `StudentDto`.
2. Rejecting an invalid student — missing name/email or invalid email returns `400` with errors.
3. Creating a task for an existing student — `201 Created` and returned `TaskDto`.
4. Rejecting a task for a non-existent student — `400 Bad Request` (or `404` depending on design) — per requirements, reject creation for non-existent student.
5. Completing a task — `PUT /api/tasks/{id}/complete` returns `204` and `IsCompleted` becomes true in store.
6. Requesting a non-existent task — `GET /api/tasks/{id}` returns `404`.

Operational notes
-----------------

- Keep controllers thin: map DTOs to service calls and return standardized responses.
- Do not expose EF Core entities directly from controllers; always map to DTOs.
- Use nullable reference types and annotate public APIs.
- All DB calls should be asynchronous (`ToListAsync`, `FindAsync`, `SaveChangesAsync`).

Project file suggestions
------------------------

- `src/StudentTaskManager.Api/` — API project (controllers, DTOs)
- `src/StudentTaskManager.Application/` — services, interfaces, DTO mappings
- `src/StudentTaskManager.Domain/` — EF Core entities and repository interfaces (optional)
- `src/StudentTaskManager.Infrastructure/` — `DbContext`, EF Core configurations, migrations
- `tests/StudentTaskManager.Tests/` — xUnit tests (unit + integration)

Runbook (quick start)
---------------------

1. Configure connection string in `appsettings.Development.json` (do not check secrets into source).
2. Run migrations locally:

```powershell
dotnet ef migrations add Initial -p src/StudentTaskManager.Infrastructure -s src/StudentTaskManager.Api
dotnet ef database update -p src/StudentTaskManager.Infrastructure -s src/StudentTaskManager.Api
```

1. Run the API:

```powershell
dotnet run --project src/StudentTaskManager.Api
```

1. Run tests:

```powershell
dotnet test
```

Acceptance
----------

This SPEC covers the functional and non-functional requirements in `Requirements.md`. Use this as the source for implementation and test creation.
