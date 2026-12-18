# Library Management System – Backend

A RESTful Library Management API built with **ASP.NET Core .NET 11**, Entity Framework Core, SQL Server, and ASP.NET Core Identity.

The system provides book management, borrowing and returning functionality, JWT authentication, and role-based authorization (RBAC).

## Tech Stack

- .NET 11 / ASP.NET Core Web API
- Entity Framework Core 11
- Microsoft SQL Server
- ASP.NET Core Identity
- JWT Bearer Authentication
- Role-Based Access Control (RBAC)
- API Versioning
- Docker
- NUnit (Unit Testing)

## Architecture

The backend follows a layered architecture to separate responsibilities.

```text
Controllers
    |
    v
Services
    |
    v
Repositories
    |
    v
ApplicationDbContext
    |
    v
SQL Server
```

- **Controllers:** Handle HTTP requests and responses.
- **Services:** Implement business logic and validation.
- **Repositories:** Handle database operations.
- **ApplicationDbContext:** Manages database access through EF Core.

## Features

### Authentication and Authorization
- User registration and login.
- JWT-based authentication.
- Password management through ASP.NET Core Identity.
- Role-based authorization.

### User Roles

| Feature | EndUser | Moderator | Admin |
|---|:---:|:---:|:---:|
| Browse books | ✓ | ✓ | ✓ |
| Search books | ✓ | ✓ | ✓ |
| Borrow books | ✓ | ✓ | ✓ |
| Return books | ✓ | ✓ | ✓ |
| Create books | | ✓ | ✓ |
| Update books | | ✓ | ✓ |
| Delete books | | | ✓ |
| View deleted books | | ✓ | ✓ |
| Restore deleted books | | ✓ | ✓ |

### Book Management
- Create multiple books.
- Retrieve books with pagination.
- Search by title, author, ISBN, category, and availability.
- Update book information.
- Soft-delete books.
- Retrieve deleted books.
- Restore deleted books.
- Track `CreatedBy` and `UpdatedBy` audit information.

### Borrowing Management
- Borrow multiple books in one request.
- Validate book availability.
- Automatically update available copy counts.
- Default borrowing period of 7 days.
- Support configurable borrowing periods per user.
- Return multiple borrowed books in one request.
- Track borrowing and return history.

## API Endpoints

Base URL: `/api/v1`

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/auth/register` | Register user |
| POST | `/auth/login` | Login |

### Books

| Method | Endpoint | Description |
|---|---|---|
| POST | `/book/bulk` | Get paginated books |
| GET | `/book/{id}` | Get book by ID |
| GET | `/book/search` | Search books |
| POST | `/book` | Create books |
| PUT | `/book/{id}` | Update book |
| DELETE | `/book/{id}` | Soft-delete book |
| GET | `/book/deleted` | Get deleted books |
| PUT | `/book/{id}/restore` | Restore book |

### Borrowing

| Method | Endpoint | Description |
|---|---|---|
| POST | `/borrow` | Borrow books |
| GET | `/borrow/my` | Get borrowing history |
| PUT | `/borrow/details/return` | Return borrowed books |

*Check the actual controller routes if they differ from these examples.*

## Database Setup

Configure your SQL Server connection string in your local configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING"
  }
}
```

## Entity Framework Migrations

Create a migration:

```bash
dotnet ef migrations add MigrationName
```

Update the database:

```bash
dotnet ef database update
```

If running commands from the solution root:

```bash
dotnet ef migrations add MigrationName \
  --project LibraryManagementService \
  --startup-project LibraryManagementService

dotnet ef database update \
  --project LibraryManagementService \
  --startup-project LibraryManagementService
```

## Run the Application

```bash
dotnet restore
dotnet build
dotnet run --project LibraryManagementService
```

## Run Unit Tests

```bash
dotnet test LibraryManagementTest
```

## API Testing

API endpoints can be tested using Bruno.

Recommended test scenarios:
- User registration and login.
- JWT authentication.
- Role-based authorization.
- Book CRUD operations.
- Search and pagination.
- Borrowing and returning books.
- Soft-delete and restore operations.

## Security

- Password hashing handled by ASP.NET Core Identity.
- JWT authentication.
- Role-based endpoint protection.
- Input validation.
- Soft-delete support.
- Audit tracking.

## Project Structure

```text
LibraryManagement/
├── LibraryManagementService/
│   ├── Controllers/
│   ├── Services/
│   ├── Repositories/
│   ├── Models/
│   ├── DTOs/
│   ├── Data/
│   ├── Migrations/
│   └── Program.cs
│
└── LibraryManagementTest/
```

## Author

Library Management System – Backend
