# TodoApp

[English](README.en.md) | [Español](README.md)

## Descripcion

TodoApp es una aplicacion web para gestionar tareas personales. Permite a los usuarios registrarse e iniciar sesion, crear tareas, consultar su listado con paginacion, editar su estado o contenido y eliminarlas. Las operaciones estan protegidas mediante autenticacion y los datos se almacenan por usuario.

## Stack tecnologico

- **Backend:** ASP.NET Core MVC 9
- **Lenguaje:** C#
- **Base de datos:** PostgreSQL
- **Acceso a datos:** Entity Framework Core 9 con Npgsql
- **Autenticacion:** ASP.NET Core Identity
- **Validacion y resultados:** FluentValidation y FluentResults
- **Frontend:** Razor Views, JavaScript, Bootstrap y jQuery
- **Contenedores:** Docker y Docker Compose

## Requisitos

- .NET 9 SDK
- Docker Desktop (opcional, para ejecutar la aplicacion y PostgreSQL con Compose)

## Ejecucion local

Desde la raiz del repositorio:

```bash
docker compose up --build
```

La aplicacion queda publicada por defecto en `http://localhost:8082` y PostgreSQL en `localhost:5433`.

Para ejecutar solamente el proyecto web:

```bash
dotnet run --project TodoApp.Web/TodoApp.Web.csproj
```
