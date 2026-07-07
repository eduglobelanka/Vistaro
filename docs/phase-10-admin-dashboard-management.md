# Phase 10 Admin Dashboard and Management APIs

Implemented only Admin Dashboard and Management APIs.

## Scope

Added:

- Admin dashboard statistics.
- Admin user listing, detail, activate, and deactivate APIs.
- Shop owner listing, detail, approve, and reject APIs.
- Business document listing, approve, and reject APIs.
- Job posting listing, approve, close, and deactivate APIs.
- Job application listing API.

Not added:

- Notifications.
- New admin UI.
- Non-admin access to admin routes.

## Endpoints

Admin-only:

- `GET /api/admin/dashboard/stats`
- `GET /api/admin/users`
- `GET /api/admin/users/{id}`
- `PUT /api/admin/users/{id}/activate`
- `PUT /api/admin/users/{id}/deactivate`
- `GET /api/admin/shop-owners`
- `GET /api/admin/shop-owners/{id}`
- `PUT /api/admin/shop-owners/{id}/approve`
- `PUT /api/admin/shop-owners/{id}/reject`
- `GET /api/admin/business-documents`
- `PUT /api/admin/business-documents/{id}/approve`
- `PUT /api/admin/business-documents/{id}/reject`
- `GET /api/admin/job-postings`
- `PUT /api/admin/job-postings/{id}/approve`
- `PUT /api/admin/job-postings/{id}/close`
- `PUT /api/admin/job-postings/{id}/deactivate`
- `GET /api/admin/job-applications`

## Business Rules

- Only users with the `Admin` role can access these endpoints.
- Rejected shop owners and business documents can store an admin comment.
- Admin status changes update audit timestamps where the entity supports them.
- Admin responses do not expose sensitive student fields such as right-to-work share codes.
- Lists support pagination and basic filtering.

## Migration

Applied migration:

- `AddAdminManagementAuditFields`

Fields added:

- `ShopOwnerProfiles.AdminComment`
- `BusinessDocuments.UpdatedAt`
