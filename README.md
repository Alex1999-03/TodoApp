# TodoApp

[English](README.md) | [Español](README.es.md)

## Description

TodoApp is a web application for managing personal tasks. Users can register and sign in, create tasks, browse a paginated task list, edit task details or completion status, and delete tasks. The application requires authentication for task management and stores tasks per user.

## Technology stack

- **Backend:** ASP.NET Core MVC 9
- **Language:** C#
- **Database:** PostgreSQL
- **Data access:** Entity Framework Core 9 with Npgsql
- **Authentication:** ASP.NET Core Identity
- **Validation and result handling:** FluentValidation and FluentResults
- **Frontend:** Razor Views, JavaScript, Bootstrap, and jQuery
- **Containers:** Docker and Docker Compose

## Requirements

- .NET 9 SDK
- Docker Desktop (optional, to run the application and PostgreSQL with Compose)

## Run locally

From the repository root:

```bash
docker compose up --build
```

By default, the application is available at `http://localhost:8082` and PostgreSQL at `localhost:5433`.

To run only the web project:

```bash
dotnet run --project TodoApp.Web/TodoApp.Web.csproj
```
