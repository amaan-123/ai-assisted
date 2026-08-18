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
