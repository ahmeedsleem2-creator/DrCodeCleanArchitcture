🧼 DrCodeCleanArchitecture

A modular, scalable .NET solution following Clean Architecture principles, implementing separation of concerns through API, Application, Core, and Infrastructure layers.
This structure ensures maintainability, testability, and flexibility for future growth.

📁 Solution Structure

DrCodeCleanArchitecture
│
├── DrCodeCleanArchitecture.API
│   ├── Dependencies
│   └── (Controllers, Middlewares, etc.)
│
├── DrCodeCleanArchitecture.Application
│   ├── Common
│   │   ├── MappingProfile.cs
│   │   ├── Pagination.cs
│   │   ├── PaginatedResult.cs
│   │   └── Result.cs
│   ├── Dependencies
│   └── (CQRS Commands/Queries, Validators, Handlers)
│
├── DrCodeCleanArchitecture.Core
│   ├── Entities
│   │   └── BaseEntity.cs
│   ├── Interfaces
│   │   └── IGenericRepository.cs
│
├── DrCodeCleanArchitecture.Infrastructure
│   ├── Dependencies
│   ├── EF Core Context
│   ├── Repositories
│   ├── Configurations
│   └── (Migrations, Database setup)
│


🧱 Layer Responsibilities
1️⃣ API Layer (DrCodeCleanArchitecture.API)

Entry point of the system (Controllers).

Handles HTTP requests and responses.

Uses MediatR to send requests to the Application layer.

Contains minimal logic — delegates all work to Application.


2️⃣ Application Layer (DrCodeCleanArchitecture.Application)

Contains all business use cases (Clean Architecture rule: no external dependency).

Key folders:

Common → shared utilities

MappingProfile.cs → AutoMapper config

Result.cs → Base API response

Pagination.cs + PaginatedResult.cs → Paging helpers

Validators → FluentValidation rules

Commands & Queries (CQRS)

Handlers → Executes business logic

Depends only on Core.

3️⃣ Core Layer (DrCodeCleanArchitecture.Core)

Pure domain layer, containing:

Entities

BaseEntity.cs → base for all domain entities

Interfaces

IGenericRepository.cs → abstraction for repository pattern

This layer has no dependencies.

4️⃣ Infrastructure Layer (DrCodeCleanArchitecture.Infrastructure)

Implements all external concerns:

EF Core DbContext

Repository implementations of IGenericRepository

Migrations

Database configurations

External services (Email, File storage, etc.)

The API and Application layers depend on Infrastructure only through interfaces, following Dependency Inversion.

🧰 Technologies Used
| Layer          | Technologies                                       |
| -------------- | -------------------------------------------------- |
| API            | .NET 9, MediatR, FluentValidation                  |
| Application    | AutoMapper, Mediator Pattern, CQRS                 |
| Core           | Pure C# Entities, Repository Abstractions          |
| Infrastructure | EF Core 9, SQL Server Provider, Repository Pattern |

📦 Features
Clean separation of concerns

CQRS with MediatR

Repository pattern

AutoMapper integration

FluentValidation

Paginated responses

Generic Result handling

Extensible for microservices
