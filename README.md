# Desafio-API-simples-de-Clientes

Customer CRUD API built as a **time-boxed technical challenge** (delivered within one day) with **.NET 8** and **Clean Architecture**.

## Structure

| Project | Role |
|---|---|
| `DesafioAPI.Domain` | Entities, DTOs, responses and ports |
| `DesafioAPI.Application` | Services, manager ports and AutoMapper profiles |
| `DesafioAPI.Infrastructure` | EF Core (SQLite), mappings and repositories |
| `DesafioAPI.Controller` | ASP.NET Core Web API with Swagger |

SOLID applied throughout (mainly Single Responsibility and Open/Closed), with interfaces and dependency injection for low coupling.

## Stack

.NET 8, ASP.NET Core, Entity Framework Core, SQLite, AutoMapper, Swagger.

## Running

```bash
dotnet run --project DesafioAPI.Controller/DesafioAPI.Controller
```

Swagger UI opens at `/swagger`. The SQLite database is created on first run.

## Known limitations (left out because of the deadline)

- Error codes in the response object (result pattern).
- Docker setup.
- Dependency injection registration split per project.
- State machine and self-validating domain objects (DDD).
- Custom exceptions.
