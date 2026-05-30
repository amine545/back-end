# User Management API

ASP.NET Core Web API for TechHive Solutions — manage user records with CRUD operations, validation, and middleware.

## Features

- **CRUD endpoints** — GET, POST, PUT, DELETE for `/api/users`
- **Input validation** — required fields, email format, duplicate detection
- **Middleware pipeline**
  - Error handling (standardized JSON errors)
  - Token-based authentication (`Bearer` token)
  - Request/response logging for auditing

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

## Run the API

```bash
dotnet run --launch-profile http
```

- Swagger UI: http://localhost:5062/swagger
- API base URL: http://localhost:5062/api/users

## Authentication

Include this header on all API requests (except Swagger):

```
Authorization: Bearer techhive-secret-token-2024
```

Token is configured in `appsettings.json` under `Authentication:ApiToken`.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/users` | List all users |
| GET | `/api/users/{id}` | Get user by ID |
| POST | `/api/users` | Create a user |
| PUT | `/api/users/{id}` | Update a user |
| DELETE | `/api/users/{id}` | Delete a user |

## Testing

Use `UserManagementAPI.http` (VS Code / Cursor REST Client) or Postman.

## Copilot Documentation

- `COPILOT_DOCUMENTATION.md` — Activity 1: code generation and enhancement
- `COPILOT_DEBUGGING_DOCUMENTATION.md` — Activity 2: debugging and validation fixes
- `COPILOT_MIDDLEWARE_DOCUMENTATION.md` — Activity 3: middleware implementation

## Project Structure

```
UserManagementAPI/
├── Controllers/       # API endpoints
├── Models/            # User entity
├── Services/          # Business logic
├── Validation/        # Input validation
├── Middleware/        # Logging, auth, error handling
└── Configuration/     # App settings binding
```
