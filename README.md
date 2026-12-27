# Employee Management System

A RESTful Web API for managing employees and departments. **Status: in development.**

## Tech Stack
C#, .NET 10, ASP.NET Core Web API, Entity Framework Core, SQL Server, LINQ, Swagger

## Features
- Employee CRUD (create, read, update, delete)
- Departments (create, read) with a one-to-many relationship to employees
- Search, filtering by department, sorting and pagination
- DTOs and data validation
- Service layer with dependency injection
- Global exception handling middleware and logging

## Getting Started
1. Clone the repository.
2. Set `ConnectionStrings:DefaultConnection` in `appsettings.json` to your SQL Server.
3. In Visual Studio's Package Manager Console, run `Update-Database`.
4. Run the project and open `/swagger`.

## Endpoints
| Method | Route | Description |
|---|---|---|
| GET | /api/Employees | List (Search, DepartmentId, SortBy, Descending, Page, PageSize) |
| GET | /api/Employees/{id} | Get one employee |
| POST | /api/Employees | Add an employee |
| PUT | /api/Employees/{id} | Update an employee |
| DELETE | /api/Employees/{id} | Delete an employee |
| GET | /api/Departments | List departments |
| GET | /api/Departments/{id} | Get one department |
| POST | /api/Departments | Add a department |

## Planned
JWT authentication and authorization, unit and integration tests.
