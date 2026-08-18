## 1. Requirements / Specification

### Project: Student Task Manager API

Build a REST API for managing tasks assigned to students.

### Objective

The application allows users to:

* Create a student
* Create a task for a student
* View students
* View tasks
* Mark a task as completed
* Delete a task

### Student

A student has:

* `Id`
* `Name`
* `Email`
* `CreatedAt`

Rules:

* `Name` is required.
* `Email` is required.
* `Email` must have a valid email format.
* Email addresses must be unique.

### Task

A task has:

* `Id`
* `Title`
* `Description`
* `DueDate`
* `IsCompleted`
* `StudentId`
* `CreatedAt`

Rules:

* `Title` is required.
* `Title` must be between 3 and 100 characters.
* `Description` is optional.
* `DueDate` is required.
* `StudentId` must refer to an existing student.
* A task is initially incomplete.
* A task cannot be created for a non-existent student.

### API endpoints

#### Students

```text
GET    /api/students
GET    /api/students/{id}
POST   /api/students
```

#### Tasks

```text
GET    /api/tasks
GET    /api/tasks/{id}
POST   /api/tasks
PUT    /api/tasks/{id}/complete
DELETE /api/tasks/{id}
```

### Expected behavior

* Return `200 OK` for successful GET requests.
* Return `201 Created` when a student or task is successfully created.
* Return `204 No Content` when a task is successfully deleted or completed where appropriate.
* Return `404 Not Found` when a requested student/task does not exist.
* Return `400 Bad Request` for invalid input.
* Do not expose database entities directly from controllers.
* Use DTOs for API input/output.

### Architecture

Use a simple layered architecture:

```text
API
 ↓
Application/Services
 ↓
Data Access
 ↓
SQL Server
```

Controllers should not contain business logic or directly access `DbContext`.

### Persistence

Use:

* Entity Framework Core
* SQL Server

Use EF Core migrations for database schema management.

The application should be designed so that the database provider is configured through dependency injection and configuration rather than being tightly coupled to controllers or business logic.
The connection string must be stored in configuration and must not be hard-coded in source code or committed with secrets.

### Testing

Add automated tests for at least:

* Creating a valid student
* Rejecting an invalid student
* Creating a task for an existing student
* Rejecting a task for a non-existent student
* Completing a task
* Requesting a non-existent task

### Non-functional requirements

* Use asynchronous APIs for database operations.
* Use dependency injection.
* Use appropriate HTTP status codes.
* Use nullable reference types.
* Keep methods small and focused.
* Do not introduce unnecessary dependencies.
* Do not hard-code configuration or secrets.
* Keep the implementation simple; do not over-engineer the application.

### Acceptance criteria

The feature is considered complete when:

1. The API builds successfully.
2. All automated tests pass.
3. All specified endpoints work.
4. Validation rules are enforced.
5. Invalid IDs return appropriate `404` responses.
6. Controllers do not directly access the database.
7. DTOs are used instead of exposing EF Core entities.
8. EF Core migrations can create the database successfully.
9. The implementation follows the repository's Copilot instructions.
10. No unrelated files or functionality are changed.

---

# 2. `.github/copilot-instructions.md`

Create:

```text
.github/copilot-instructions.md
```

Put the following in it:

```markdown
# Copilot Instructions

## Project

This repository contains a small ASP.NET Core Web API called Student Task Manager.

The application manages students and tasks assigned to students.

The goal of this project is to demonstrate maintainable, testable and production-oriented development practices while using AI-assisted development.

## General AI Development Rules

- Inspect the existing repository before making changes.
- Understand the existing architecture before introducing new code.
- Prefer small, focused changes.
- Do not rewrite or refactor unrelated code.
- Do not introduce new libraries or frameworks unless they are necessary and the reason is explained.
- Preserve existing functionality when modifying the application.
- When requirements are ambiguous, identify the ambiguity before making a significant architectural decision.
- Do not make assumptions about business behavior that contradict the requirements.
- Prefer simple solutions over unnecessary abstractions.

## Architecture

Use the following architecture:

API
→ Application/Services
→ Data Access
→ SQL Server

### Controllers

- Controllers are responsible for HTTP concerns only.
- Controllers must not contain business logic.
- Controllers must not directly access Entity Framework Core DbContext.
- Controllers should delegate application behavior to services.
- Use appropriate HTTP status codes.
- Use DTOs for API requests and responses.

### Application / Services

- Business logic belongs in the application/service layer.
- Services should be focused and have clear responsibilities.
- Services should not depend on HTTP-specific concepts unless necessary.
- Use dependency injection for dependencies.

### Data Access

- Entity Framework Core is used for persistence.
- Keep database access inside the data-access layer.
- Use asynchronous EF Core operations for I/O.
- Use `AsNoTracking()` for read-only queries where appropriate.
- Do not expose EF Core entities directly through API responses.

## C# Standards

- Use modern C# features where they improve readability.
- Use nullable reference types.
- Prefer clear and descriptive names.
- Keep methods small and focused.
- Avoid unnecessary comments.
- Comments should explain why something is done, not simply describe what the code does.
- Prefer early validation and clear error handling.
- Do not use `dynamic` unless there is a strong technical reason.

## API Standards

- Follow REST conventions.
- Use DTOs for request and response models.
- Validate incoming request data.
- Return `400 Bad Request` for invalid input.
- Return `404 Not Found` when a requested resource does not exist.
- Return `201 Created` when a resource is successfully created.
- Return appropriate `204 No Content` responses where applicable.
- Do not expose internal database implementation details through API responses.

## Entity Framework Core / SQL Server

- Use Entity Framework Core for persistence.
- Use SQL Server as the database provider.
- Use EF Core migrations for database schema changes.
- Do not manually modify the database schema when a migration should be used.
- Use asynchronous database operations.
- Use `AsNoTracking()` for read-only queries where appropriate.
- Avoid unnecessary database queries.
- Do not load related data when it is not required.
- Project only the fields required by an API response when appropriate.
- Avoid returning large unnecessary object graphs.
- Keep the SQL Server connection string in configuration.
- Never hard-code database credentials or secrets.
- Never commit database credentials or secrets to source control.
- Do not use raw SQL unless there is a clear requirement or measurable technical reason.

## Validation

The following business rules must be preserved:

### Student

- Name is required.
- Email is required.
- Email must have a valid format.
- Email addresses must be unique.

### Task

- Title is required.
- Title must contain between 3 and 100 characters.
- Description is optional.
- DueDate is required.
- StudentId must reference an existing student.
- New tasks must initially have `IsCompleted = false`.

Do not weaken or remove these rules without an explicit requirement.

## Security

- Never hard-code passwords, API keys, tokens or other secrets.
- Never commit secrets to source control.
- Never disable validation, authentication or authorization simply to make tests pass.
- Do not execute destructive commands unless explicitly required.
- Do not modify files outside the project unnecessarily.

## Testing

- Add tests for new behavior.
- Tests should verify behavior rather than implementation details.
- Include both successful and failure scenarios.
- Run the relevant test suite after making changes.
- If tests fail, investigate the actual failure rather than suppressing or bypassing the test.
- Do not remove or weaken tests simply to make the test suite pass.

## AI Agent Workflow

When implementing a feature:

1. Inspect the relevant existing files.
2. Identify the architectural location for the change.
3. Explain the proposed approach if the change is significant.
4. Implement the smallest reasonable change.
5. Add or update tests.
6. Build the project.
7. Run the relevant tests.
8. Investigate and fix failures.
9. Review the final diff.
10. Report what changed and any remaining concerns.

Do not skip testing merely because the implementation appears straightforward.

## Human Approval

The AI agent must not assume that generated code is automatically correct.

Before considering a feature complete:

- Requirements must be checked.
- Tests must pass.
- The final diff must be reviewed.
- Potential security or architectural issues must be identified.
- Unrelated changes must be removed.

The developer remains responsible for approving the final implementation.

## Dependency Policy

Before adding a new NuGet package:

- Check whether the existing framework already provides the required functionality.
- Avoid adding a dependency for a trivial requirement.
- Explain why the dependency is necessary.
- Prefer well-maintained and widely used packages.

## Scope Control

Do not:

- Add authentication unless explicitly requested.
- Add authorization unless explicitly requested.
- Add Docker unless explicitly requested.
- Add cloud services unless explicitly requested.
- Add a frontend unless explicitly requested.
- Introduce CQRS, MediatR, repository abstractions or other architectural patterns unless the requirements justify them.
- Perform unrelated refactoring.

The objective is to keep this project small enough to understand completely.

## Definition of Done

A feature is complete only when:

- The implementation satisfies the requirements.
- The architecture is respected.
- Validation is implemented.
- Appropriate tests exist.
- The project builds successfully.
- Tests pass.
- No secrets are introduced.
- No unrelated files are changed.
- The final implementation has been reviewed by the developer.
```

## How to use this for your interview exercise

Don't give Copilot the entire solution yourself.

Your experiment should now be:

**Requirements → Spec → Copilot instructions → ask Copilot to plan → review its plan → generate tasks → let Agent implement → observe tool calls → tests → review diff.**

That will give you a genuine demonstration of **spec-driven + agentic + guarded AI-assisted development**, rather than simply asking Copilot to write an API.
