# Starbucks Web API - ASP.NET Core 9 y Entity Framework Core

Proyecto de curso basado en una Web API para mantenimiento del menu de cafes de Starbucks.

## Tecnologias

- ASP.NET Core 9
- Entity Framework Core 9.0.2
- SQLite para desarrollo local
- PostgreSQL preparado para produccion
- Arquitectura por capas: API, Application, Persistence y Domain

## Estructura

```text
src/
  Starbucks.API/           Entrada HTTP, controladores y configuracion
  Starbucks.Application/   DTOs, interfaces y servicios de aplicacion
  Starbucks.Persistence/   DbContext, configuraciones y proveedores EF Core
  Starbucks.Domain/        Entidades del dominio
```

## Ejecucion

```bash
dotnet restore
dotnet ef migrations add InitialCreate --project src/Starbucks.Persistence --startup-project src/Starbucks.API
dotnet ef database update --project src/Starbucks.Persistence --startup-project src/Starbucks.API
dotnet run --project src/Starbucks.API
```

Luego abrir:

```text
https://localhost:5001/swagger
```

## Endpoints principales

- `GET /api/coffees`
- `GET /api/coffees/{id}`
- `POST /api/coffees`
- `PUT /api/coffees/{id}`
- `DELETE /api/coffees/{id}`

## Repositorio

Para subirlo a GitHub:

```bash
git init
git add .
git commit -m "Proyecto ASP.NET Core 9 con Entity Framework"
git branch -M main
git remote add origin https://github.com/usuario/starbucks-webapi.git
git push -u origin main
```
