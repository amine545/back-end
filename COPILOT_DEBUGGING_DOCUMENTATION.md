# Copilot Debugging Documentation

This document summarizes bugs identified in the User Management API and how Microsoft Copilot helped resolve them during Activity 2.

## Bugs Identified

### 1. Missing Input Validation

**Issue:** Users could be created or updated with empty names, invalid email formats, or excessively long field values. A null request body could also cause unhandled exceptions.

**Copilot suggestion:** Centralize validation in a dedicated `UserValidator` class with rules for required fields, email format, and max lengths.

**Fix:** Added `Validation/UserValidator.cs` with validation for:
- Required `FirstName`, `LastName`, and `Email`
- Valid email format using `MailAddress`
- Max length limits (100 chars for names/department, 255 for email)
- Null body detection
- Rejection of client-supplied `Id` on POST

### 2. Non-Existent User Errors

**Issue:** Retrieving, updating, or deleting users with invalid or non-existent IDs produced inconsistent responses. Negative IDs were not rejected.

**Copilot suggestion:** Validate that IDs are positive integers and return consistent `404 Not Found` or `400 Bad Request` responses.

**Fix:** Added ID validation (`id <= 0` returns `400 Bad Request`) and consistent `404` messages for missing users across all endpoints.

### 3. Unhandled Exceptions / API Crashes

**Issue:** Unexpected exceptions (e.g., duplicate emails, null references) could crash requests without a proper error response.

**Copilot suggestion:** Add global exception handling middleware and try-catch blocks in controllers with structured logging.

**Fix:**
- Added `Middleware/ExceptionHandlingMiddleware.cs` to catch unhandled exceptions and return JSON error responses
- Wrapped controller actions in try-catch blocks with `ILogger` for diagnostics
- Mapped `InvalidOperationException` to `409 Conflict` for duplicate email scenarios

### 4. Duplicate Email Addresses

**Issue:** Multiple users could be registered with the same email address.

**Copilot suggestion:** Check for existing emails before create/update operations.

**Fix:** Added `EmailExists()` to `IUserService` and duplicate checks in `CreateUser` and `UpdateUser`.

### 5. Performance Bottleneck on GET /users

**Issue:** User lookups used linear search (`FirstOrDefault`) on a `List`, which degrades as the user base grows. The internal list was also exposed directly, allowing unintended modification.

**Copilot suggestion:** Use a dictionary for O(1) lookups, return cloned copies, and use thread-safe collections for concurrent access.

**Fix:**
- Replaced `List<User>` with `ConcurrentDictionary<int, User>` for fast ID-based lookups
- `GetAllUsers()` returns cloned, ordered copies instead of the internal collection
- Used `Interlocked.Increment` for safe ID generation under concurrent requests

## Edge Case Test Results

| Test Case | Expected | Result |
|-----------|----------|--------|
| GET `/api/users/9999` | 404 Not Found | Pass |
| GET `/api/users/-1` | 400 Bad Request | Pass |
| POST with empty body | 400 Validation failed | Pass |
| POST with invalid email | 400 Validation failed | Pass |
| POST duplicate email | 409 Conflict | Pass |
| PUT non-existent user | 404 Not Found | Pass |
| DELETE non-existent user | 404 Not Found | Pass |
| GET all users | 200 OK (ordered list) | Pass |

## How Copilot Streamlined Debugging

1. **Code analysis** — Copilot reviewed the controller and service layers and flagged missing validation, exposed collections, and absent global error handling.
2. **Targeted fixes** — Copilot generated the validator, middleware, and service refactor patterns that matched ASP.NET Core conventions.
3. **Edge case coverage** — Copilot suggested test scenarios (invalid IDs, null bodies, duplicate emails) used to validate the fixes.
4. **Documentation** — Copilot helped structure this summary linking each bug to its root cause and resolution.

## Run Tests

```bash
cd UserManagementAPI
dotnet run --launch-profile http
```

Use `UserManagementAPI.http` or Postman with the edge-case requests included at the bottom of that file.
