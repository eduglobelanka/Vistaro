# Phase 2 Authentication

## Scope

Implemented authentication only:

- ASP.NET Core Identity.
- JWT access tokens.
- Refresh tokens.
- Role management.
- Roles: `Admin`, `Student`, `ShopOwner`.

Not implemented:

- Student profile creation.
- Shop owner profile creation.
- Admin dashboard features.
- Job posting.
- Job applications.

## Endpoints

`POST /api/auth/register`

- Public.
- Creates an Identity user.
- Accepts only `Student` or `ShopOwner` roles.

`POST /api/auth/login`

- Public.
- Returns access token, refresh token, expiry values, and user summary.

`POST /api/auth/refresh-token`

- Public.
- Rotates a valid refresh token and returns a new token pair.

`POST /api/auth/revoke-refresh-token`

- Requires authentication.
- Revokes a refresh token.

`GET /api/auth/me`

- Requires authentication.
- Returns the current authenticated user summary.

`GET /api/roles`

- Requires `Admin`.
- Lists roles.

`POST /api/roles`

- Requires `Admin`.
- Creates one of the configured roles if missing.

`POST /api/roles/assign`

- Requires `Admin`.
- Assigns a role to a user.

`POST /api/roles/remove`

- Requires `Admin`.
- Removes a role from a user.

## Initial Admin

Set `SeedAdmin:Email` and `SeedAdmin:Password` in configuration to seed the first admin user at startup.

## Database

The Identity DbContext is `VistroDbContext`. Migrations were not generated because the installed SDK is .NET 9 and the project targets `net10.0`.
