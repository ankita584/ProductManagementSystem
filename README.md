# Product Management System API

RESTful Backend API built with ASP.NET Core Web API (.NET 8) following Clean Architecture principles, Repository Pattern, and Unit of Work Pattern.

## Features

- Product CRUD Operations
- Item Management
- JWT Authentication
- Refresh Token Support
- Role-Based Authorization
- Repository Pattern
- Unit of Work Pattern
- Entity Framework Core
- SQL Server Database
- FluentValidation
- Validation Filter
- Global Exception Handling Middleware
- Security Headers Middleware
- Custom File Logging
- AutoMapper
- Swagger/OpenAPI Documentation
- Docker Support

## Technology Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- AutoMapper
- FluentValidation
- Swagger / OpenAPI
- Docker
- xUnit
- Moq

---

## Solution Structure

```text
ProductManagementSystem
│
├── ProductAPI
│   ├── Controllers
│   ├── Extensions
│   ├── Filters
│   ├── Middleware
│   ├── Logs
│   ├── Program.cs
│   ├── appsettings.json
│   └── Dockerfile
│
├── ProductAPI.Application
│   ├── DTOs
│   ├── Interfaces
│   ├── Mapping
│   ├── Services
│   └── Validations
│
├── ProductAPI.Domain
│   ├── Entities
│   ├── Enums
│   ├── Events
│   └── Exceptions
│
├── ProductAPI.Infrastructure
│   ├── Data
│   ├── Identity
│   ├── Logging
│   ├── Migrations
│   └── Services
│
├── ProductAPI.API.Tests
├── ProductAPI.Application.Tests
└── ProductAPI.Infrastructure.Tests
```

---

## Database Schema

### Product

| Column | Type |
|----------|----------|
| Id | INT |
| ProductName | NVARCHAR(255) |
| CreatedBy | NVARCHAR(100) |
| CreatedOn | DATETIME |
| ModifiedBy | NVARCHAR(100) |
| ModifiedOn | DATETIME |

### Item

| Column | Type |
|----------|----------|
| Id | INT |
| ProductId | INT |
| Quantity | INT |

---

## Authentication

JWT Authentication has been implemented.

### Demo Credentials

Username: admin

Password: admin123

### Login Endpoint

```http
POST /api/auth/login
```

Returns:

```json
{
  "token": "jwt-token"
}
```

---

## API Endpoints

### Products

| Method | Endpoint | Description |
|----------|----------|----------|
| GET | /api/products | Get all products |
| GET | /api/products/{id} | Get product by id |
| POST | /api/products | Create a product |
| PUT | /api/products/{id} | Update a product |
| DELETE | /api/products/{id} | Delete a product |

### Related Resources

| Method | Endpoint | Description |
|----------|----------|----------|
| GET | /api/products/{productId}/items | Get items for a product |

---

## Validation

Request validation is implemented using FluentValidation.

Validation includes:

- Required fields
- Input constraints
- Request model validation

---

## Error Handling

Global exception handling middleware has been implemented.

Common responses:

```json
{
  "message": "Product not found"
}
```

---

## Configuration

Update the connection string in `appsettings.json` before running the application.

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ProductDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```
---

## Running the Application

### Using Visual Studio

1. Open solution in Visual Studio 2022
2. Restore NuGet packages
3. Update database using Entity Framework migrations
4. Run the ProductAPI project
5. Open Swagger UI

---

## Swagger

Swagger/OpenAPI documentation is available after application startup.

Example:

```text
https://localhost:<port>/swagger
```

---

## Docker

### Build and Run

```bash
docker compose build
docker compose up
```

Docker configuration files:

```text
Dockerfile
docker-compose.yml
```

---

## Testing

The solution contains:

### API Tests

```text
ProductAPI.API.Tests
```

### Application Tests

```text
ProductAPI.Application.Tests
```

### Infrastructure Tests

```text
ProductAPI.Infrastructure.Tests
```

### Test Frameworks

- xUnit
- Moq
- FluentAssertions

The test suite covers:

- Controller Testing
- Service Layer Testing
- Repository Testing
- Validation Testing

All tests are passing successfully.

---

## Architecture Highlights

- Clean Architecture
- SOLID Principles
- Dependency Injection
- Repository Pattern
- Unit Of Work Pattern
- Service Layer
- DTO Pattern
- AutoMapper Mapping Profiles
- FluentValidation
- Global Exception Handling Middleware
- Security Headers Middleware
- JWT Authentication & Refresh Tokens
- Custom File Logging
- Docker Containerization

---

## Design Patterns Used

- Repository Pattern
- Unit Of Work Pattern
- Dependency Injection Pattern
- Middleware Pattern
- DTO Pattern
- Service Layer Pattern

---

## Author

Ankita Khade
