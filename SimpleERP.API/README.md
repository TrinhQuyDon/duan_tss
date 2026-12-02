# SimpleERP API

This is the backend for the SimpleERP system, built using ASP.NET Core Web API (Minimal APIs).

## Features

- **Employees**: CRUD operations, search, filtering by department, and pagination.
- **Departments**: CRUD operations and pagination.
- **Attendance**: Daily attendance recording, penalty calculation, and monthly reports.
- **Authentication**: JWT-based authentication and role-based access control (RBAC).

## Tech Stack

- .NET 10
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication

## Project Structure

- `Endpoints/`: Contains Minimal API definitions (e.g. `EmployeeEndpoints.cs`).
- `Repositories/`: Implements the Repository Pattern for data access.
- `Data/`: `AppDbContext` and Entity models.
- `Middlewares/`: Custom middlewares (Global Exception Handling, JWT validation).

## Running the Application

1. Update `appsettings.json` with your SQL Server connection string.
2. Run `dotnet ef database update` to apply migrations.
3. Run `dotnet run` to start the server.
