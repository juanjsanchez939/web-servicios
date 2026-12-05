# Backend · Stack-Five API (`.NET 10`)

API de **Stack-Five · Web** construida con **.NET 10**, **Clean Architecture** (capas horizontales) + **Vertical Slices** por feature, **CQRS** (`MediatR 12` + `FluentValidation`), **ASP.NET Core Controllers**, **JWT + RBAC (`Admin`/`Editor`)** y **PostgreSQL + EF Core**.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (fijado en `global.json`).
- Docker (para levantar PostgreSQL 17 y Mailpit en local).

## Arranque rápido

```bash
cd backend

# 1. Levantar PostgreSQL + Mailpit
docker compose up -d

# 2. Aplicar migraciones
dotnet ef database update --project src/StackFive.Infrastructure --startup-project src/StackFive.Api

# 3. Correr tests
dotnet test

# 4. Levantar la API en http://localhost:5000 (compatible con proxy de Vite)
dotnet run --project src/StackFive.Api
```

- Health check: `GET http://localhost:5000/api/health`
- OpenAPI JSON (dev): `GET http://localhost:5000/openapi/v1.json`
- Swagger UI (dev): `http://localhost:5000/swagger`
- Mailpit UI (dev): `http://localhost:8025`

## Endpoints principales

| Acceso | Método y ruta | Descripción |
| :--- | :--- | :--- |
| Público | `GET /api/health` | Estado de la API y conexión PostgreSQL |
| Público | `POST /api/contact` | Recibe consulta, persiste en DB y notifica por SMTP |
| Público | `POST /api/newsletter` | Suscripción idempotente al newsletter |
| Público | `POST /api/newsletter/unsubscribe` | Baja por token único |
| Público | `GET /api/posts`, `GET /api/posts/{slug}` | Blog publicado con filtros, paginación y relacionados |
| Público | `GET /api/services`, `/faq`, `/{slug}` | Catálogo de servicios y FAQs |
| Público | `GET /api/team`, `GET /api/team/{slug}` | Equipo y perfiles |
| Público | `GET /api/projects` | Proyectos publicados |
| Público | `POST /api/auth/login` | Emite JWT Bearer (`Admin` / `Editor`) |
| `Admin` | `GET /api/admin/contacts`, `PATCH /{id}/status` | Gestión de leads de contacto |
| `Admin` | `GET /api/admin/newsletter` | Listado de suscriptores |
| `Admin` / `Editor` | `GET/POST/PUT/DELETE /api/admin/posts` | CRUD completo de artículos del blog (incluye borradores) |

## Usuarios semilla en desarrollo

Al levantar en `Development` se siembran automáticamente (si no existen):
- `admin@stack-five.dev` / `StackFive!Admin2026` (rol `Admin`)
- `editor@stack-five.dev` / `StackFive!Editor2026` (rol `Editor`)

## Variables de entorno en producción

- `ConnectionStrings__DefaultConnection`
- `Jwt__SecretKey` *(obligatorio, mínimo 32 caracteres)*
- `Jwt__Issuer`, `Jwt__Audience`, `Jwt__ExpirationMinutes`
- `Cors__AllowedOrigins__0`
- `Email__Enabled`, `Email__SmtpHost`, `Email__SmtpPort`, `Email__UseSsl`, `Email__Username`, `Email__Password`, `Email__FromAddress`, `Email__NotificationRecipient`

## Build Docker

```bash
cd backend
docker build -t stack-five-api:latest .
```
