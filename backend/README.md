# Backend · Stack-Five API (`.NET 10`)

API de **Stack-Five · Web** construida con **.NET 10**, **Clean Architecture** (capas horizontales) + **Vertical Slices** por feature, **CQRS** (`MediatR` + `FluentValidation`), **ASP.NET Core Controllers** y **PostgreSQL + EF Core**.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (fijado en `global.json`).
- Docker (para levantar PostgreSQL 17 y Mailpit en local).

## Arranque rápido

```bash
cd backend

# 1. Levantar PostgreSQL + Mailpit
docker compose up -d

# 2. Restaurar, compilar y correr tests
dotnet test

# 3. Levantar la API en http://localhost:5000 (compatible con proxy de Vite)
dotnet run --project src/StackFive.Api
```

- Health check: `GET http://localhost:5000/api/health`
- OpenAPI JSON (dev): `GET http://localhost:5000/openapi/v1.json`
- Swagger UI (dev): `http://localhost:5000/swagger`
- Mailpit UI (dev): `http://localhost:8025`

## Arquitectura de capas

```text
StackFive.Domain         (sin referencias externas ni frameworks)
       ▲
StackFive.Application    (CQRS: MediatR, FluentValidation, interfaces)
       ▲
StackFive.Infrastructure (EF Core, PostgreSQL, Email)  ◄── registrado solo en Program.cs
       ▲
StackFive.Api            (Controllers, Middlewares, DI, OpenAPI)
```
