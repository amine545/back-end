# Copilot Middleware Documentation

This document describes how Microsoft Copilot was used to implement and configure middleware for the TechHive Solutions User Management API (Activity 3).

## Middleware Implemented

### 1. Request Logging Middleware

**File:** `Middleware/RequestLoggingMiddleware.cs`

**Purpose:** Audit all incoming requests and outgoing responses per corporate policy.

**Logged fields:**
- HTTP method (GET, POST, PUT, DELETE)
- Request path
- Response status code

**Example log output:**
```
Incoming request: GET /api/users
Outgoing response: GET /api/users -> 200
```

### 2. Error-Handling Middleware

**File:** `Middleware/ExceptionHandlingMiddleware.cs`

**Purpose:** Standardize error responses across all endpoints.

**Behavior:**
- Catches unhandled exceptions from downstream middleware and controllers
- Returns consistent JSON: `{ "error": "Internal server error." }`
- Maps `ArgumentException` → 400, `InvalidOperationException` → 409, other exceptions → 500

### 3. Authentication Middleware

**File:** `Middleware/AuthenticationMiddleware.cs`

**Purpose:** Secure API endpoints with token-based authentication.

**Behavior:**
- Reads `Authorization: Bearer <token>` header
- Validates token against `Authentication:ApiToken` in `appsettings.json`
- Returns `401 Unauthorized` with `{ "error": "Unauthorized. ..." }` for missing or invalid tokens
- Public paths excluded: `/swagger` (for development documentation)

**Valid token (development):** `techhive-secret-token-2024`

## Middleware Pipeline Order

Configured in `Program.cs` per TechHive requirements:

```csharp
app.UseMiddleware<ExceptionHandlingMiddleware>();   // 1. First — wraps entire pipeline
app.UseMiddleware<AuthenticationMiddleware>();      // 2. Next — validates tokens
app.UseMiddleware<RequestLoggingMiddleware>();      // 3. Last — logs before endpoints
```

**Why this order:**
1. **Error-handling first** — catches exceptions from auth, logging, and controllers
2. **Authentication next** — rejects unauthorized requests before business logic
3. **Logging last** — records method, path, and status code for authenticated requests

## Copilot Prompts Used

| Step | Example Copilot Prompt |
|------|------------------------|
| Logging | "Generate middleware to log HTTP requests and responses in ASP.NET Core." |
| Error handling | "Create middleware that catches unhandled exceptions and returns JSON error responses." |
| Authentication | "Write ASP.NET Core middleware that validates Bearer tokens and returns 401 for invalid tokens." |
| Pipeline | "Configure middleware pipeline with error handling first, authentication second, logging last." |

## Test Results

| Test | Request | Expected | Result |
|------|---------|----------|--------|
| Valid token | GET `/api/users` + Bearer token | 200 OK + request logged | Pass |
| Missing token | GET `/api/users` (no header) | 401 Unauthorized | Pass |
| Invalid token | GET `/api/users` + wrong token | 401 Unauthorized | Pass |
| Trigger exception | GET `/api/users/debug/error` + valid token | 500 + `{ "error": "Internal server error." }` | Pass |
| Swagger (no token) | GET `/swagger/index.html` | 200 OK (public path) | Pass |

## How to Test

```bash
cd UserManagementAPI
dotnet run --launch-profile http
```

Use `UserManagementAPI.http` or Postman:

```
Authorization: Bearer techhive-secret-token-2024
```

Check the console for audit logs showing method, path, and status codes.

## Summary

Copilot helped generate each middleware component, suggested Bearer token validation patterns, recommended `IOptions<T>` for configuration, and confirmed the correct pipeline registration order. The result is a secure, auditable API ready for submission.
