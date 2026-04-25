# User Management API

A small ASP.NET Core **.NET 8** Web API for managing user records (CRUD). It is built as a learning/demo project (TechHive Solutions — Activity 3) with a **custom middleware pipeline**: global error handling, **Bearer token** authentication, and request logging.

Data is stored in an **in-memory** repository with a seeded sample user; restarting the app resets data unless you extend persistence.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Run the project

From the repository root:

```bash
dotnet restore
dotnet run
```

By default the **http** profile listens on **http://localhost:5290** and **https** on **https://localhost:7291** (see `Properties/launchSettings.json`). Swagger UI opens in the browser when `ASPNETCORE_ENVIRONMENT` is `Development`.

- Swagger: `http://localhost:5290/swagger` (or the HTTPS URL you use)

## Authentication

API routes (except Swagger and a few static paths) require:

```http
Authorization: Bearer <your-token>
```

Configure tokens in `appsettings.json` or `appsettings.Development.json` under the `Security` section:

| Setting | Description |
|--------|-------------|
| `RequireAuthentication` | When `false`, requests are not checked for a bearer token (local troubleshooting only). |
| `ValidBearerTokens` | List of accepted plain-text bearer tokens for this deployment. |

Development ships with a demo token in `appsettings.Development.json` (for example `dev-bearer-token-demo`). In Swagger, use **Authorize**, choose **Bearer**, and paste **only the token** (not the word `Bearer`).

**Production:** replace tokens with a proper secret store and token validation; do not commit real secrets.

## API overview

Base route: **`/api/users`**

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/api/users` | All users, or paged with `?page=1&pageSize=50` (`pageSize` clamped 1–100). |
| `GET` | `/api/users/{id}` | Single user by id. |
| `POST` | `/api/users` | Create user (JSON body). Returns `201` with `Location` header. |
| `PUT` | `/api/users/{id}` | Full replace of an existing user. |
| `DELETE` | `/api/users/{id}` | Delete user. |

User fields: `fullName`, `email`, `department`, `jobTitle` (see `Models/User.cs` and request DTOs). Email must be unique (duplicate returns **409**).

Validation failures use **ProblemDetails** (**400**). Missing/invalid bearer returns **401** JSON (`error` message).

## Middleware order

1. **Exception handling** — outermost; consistent error responses.  
2. **HTTPS redirection**  
3. **Bearer token authentication**  
4. **Request logging** — closest to controllers/endpoints.

## HTTP file (REST Client)

`UserManagementAPI.http` contains example requests for Visual Studio / VS Code REST Client: authorized calls, pagination, validation, and duplicate-email scenarios. Set `@token` to match `Security:ValidBearerTokens` in your environment file.

## Dependencies

- [Swashbuckle.AspNetCore](https://www.nuget.org/packages/Swashbuckle.AspNetCore) — OpenAPI / Swagger UI.

## License

If this is coursework, follow your institution’s submission and attribution rules. Add a license file here if you publish the repo publicly.
