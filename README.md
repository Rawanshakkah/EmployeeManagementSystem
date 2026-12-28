# Employee Management System

A RESTful Web API for managing employees and departments, with JWT authentication and role-based authorization. **Status: in development.**

## Tech Stack
C#, .NET 10, ASP.NET Core Web API, Entity Framework Core, SQL Server, LINQ, JWT, Swagger

## Features
- Employee and department CRUD with a one-to-many relationship
- Search, filtering by department, sorting and pagination
- Registration and login with hashed passwords and JWT
- Roles: any signed-in user can read, only `Admin` can create, update or delete
- Unique email and username constraints
- DTOs, data validation and a service layer with dependency injection
- Global exception handling middleware and logging

## Getting Started
1. Clone the repository.
2. Set `ConnectionStrings:DefaultConnection` in `appsettings.json` to your SQL Server.
3. Add your JWT settings with User Secrets (the key must be at least 32 characters):
   ```json
   { "Jwt": { "Key": "your-own-secret-key", "Issuer": "EmployeeManagementSystem", "Audience": "EmployeeManagementSystem" } }
   ```
4. In the Package Manager Console, run `Update-Database`.
5. Run in the Development environment and open `/swagger`.
6. Register a user. To make it an admin: `UPDATE Users SET Role = 'Admin' WHERE Username = 'your-username';` then log in again.

## Endpoints
| Method | Route | Access |
|---|---|---|
| POST | /api/Auth/register, /api/Auth/login | Public |
| GET | /api/Employees, /api/Employees/{id} | Signed-in users |
| POST, PUT, DELETE | /api/Employees | Admin |
| GET | /api/Departments, /api/Departments/{id} | Signed-in users |
| POST, PUT, DELETE | /api/Departments | Admin |

## Planned
Unit and integration tests, refresh tokens, deployment.
