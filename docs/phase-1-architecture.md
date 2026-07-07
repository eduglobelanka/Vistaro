# Phase 1 Architecture

## Goal

Create the initial ASP.NET Core backend structure without implementing future business features.

## Project Structure

```text
src/
  Vistro.Api/
  Vistro.Application/
  Vistro.Domain/
  Vistro.Infrastructure/
```

## Layer Responsibilities

`Vistro.Api`

- HTTP entry point.
- Controllers and request pipeline configuration.
- Authentication and authorization setup in later phases.

`Vistro.Application`

- Use cases and application services.
- DTOs, validation contracts, and interfaces.
- No direct dependency on infrastructure.

`Vistro.Domain`

- Core entities, enums, value objects, and domain rules.
- No dependency on other application layers.

`Vistro.Infrastructure`

- SQL Server persistence and EF Core DbContext in later phases.
- File storage, email/notification integrations, and identity integrations.
- Implements interfaces defined by Application.

## Dependency Direction

```text
Vistro.Api -> Vistro.Application
Vistro.Api -> Vistro.Infrastructure
Vistro.Infrastructure -> Vistro.Application
Vistro.Infrastructure -> Vistro.Domain
Vistro.Application -> Vistro.Domain
```

## Phase 1 Boundary

This phase intentionally stops at architecture setup. Future phases require approval before implementation.
