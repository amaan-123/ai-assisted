# Copilot / Assistant Instructions

Purpose
-------
This file tells code-generating assistants (like Copilot) how to make consistent, reviewable changes in this repository for the Student Task Manager API.

High-level constraints
- Target framework: .NET 8+ / ASP.NET Core Web API.
- Use EF Core for persistence, configured by DI from `appsettings` connection strings.
- Do not commit secrets or connection strings.
- Use nullable reference types and `async` database calls.
- Controllers must not contain business logic or directly reference `DbContext`.
- Always use DTOs for controller input/output; do not return EF Core entities.

Project layout conventions
- `src/StudentTaskManager.Api/` — controllers, DTOs, Program/Startup, API-specific concerns.
- `src/StudentTaskManager.Application/` — application services, interfaces, DTO mappers.
- `src/StudentTaskManager.Domain/` — entity classes and domain-only logic.
- `src/StudentTaskManager.Infrastructure/` — `DbContext`, EF Core entity configurations, migrations.
- `tests/` — xUnit tests.

Coding conventions for generated code
- Keep methods small and single-purpose.
- Use PascalCase for types and public members; camelCase for private variables.
- Use constructor injection for dependencies.
- Make service interfaces start with `I` (e.g., `IStudentService`).
- Use CancellationToken in long-running async methods where appropriate.

Service & Controller pattern
- Implement application service interfaces (e.g., `IStudentService`) in `Application` project.
- Services must encapsulate business logic and data access; they may depend on repository abstractions or the `DbContext` in `Infrastructure`.
- Controllers should map requests to DTOs, call service methods, and map results to response DTOs. Keep controllers free of business logic.

Validation
- Apply model validation using Data Annotations on request DTOs and/or explicit checks in services. For any rule that requires DB access (e.g., email uniqueness, student existence), perform validation in the service layer and return appropriate errors.

Error handling
- Return `400` for validation errors with `{"errors": [...]}` shape.
- Return `404` for not found resources.
- Return `201` with `Location` header for created resources.
- Return `204` for successful operations with no content.

EF Core & Migrations
- Place `DbContext` and entity type configurations in `Infrastructure`.
- Use migrations and include instructions in `README` or `SPEC.md`.
- Ensure `Student.Email` has a unique index configured.

Testing guidance (for assistants adding tests)
- Use `xUnit`.
- Integration tests: use `Microsoft.AspNetCore.Mvc.Testing` with `WebApplicationFactory<TEntryPoint>` and an in-memory `Sqlite` database for EF Core. Prefer ephemeral test databases that run in-memory to keep tests fast.
- Unit tests: mock dependencies of services (e.g., repository interfaces) and test service behavior.
- Keep tests deterministic and avoid external network or DB dependencies.

What to modify when implementing endpoints
----------------------------------------
1. Add DTOs to `src/StudentTaskManager.Api/Models`.
2. Add service interfaces to `src/StudentTaskManager.Application/Interfaces` and implementations to `src/StudentTaskManager.Application/Services`.
3. Add EF Core entities to `src/StudentTaskManager.Domain/Entities` and mappings in `src/StudentTaskManager.Infrastructure/Configurations`.
4. Register services and `DbContext` in `Program.cs`.
5. Add controllers in `src/StudentTaskManager.Api/Controllers` that consume services.
6. Add migrations in `src/StudentTaskManager.Infrastructure` and commit migration files.

Pull Request guidance for assistants
- Keep changes minimal and scoped to the feature.
- Add or update tests that cover new behavior.
- Do not modify unrelated projects or files.
- Ensure `dotnet build` and `dotnet test` pass locally before proposing a PR.

If unsure
- Ask the repository owner before changing project-level decisions (framework version, DB provider).

Quick checklist for generated code
- [ ] Controller contains no `DbContext` usage.
- [ ] Service layer contains business logic and data access.
- [ ] DTOs used for all controller input/outputs.
- [ ] Validation rules enforced with unit/integration tests.
- [ ] EF Core migrations cover DB schema (including unique index).
