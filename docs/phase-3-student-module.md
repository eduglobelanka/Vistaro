# Phase 3 Student Module

## Scope

Implemented only the Student / Job Seeker module.

Current StudentProfile design:

- Student profile entity.
- Work availability flag on the profile: `IsAvailableForWork`.
- Search/matching preference fields: `PreferredJobCategories`, `PreferredSearchRadius`, `ExpectedHourlyRate`.
- DTOs for create, update, and response.
- FluentValidation validation.
- Repository and service layer.
- Student-only profile endpoints.
- Admin read-only profile endpoint.
- EF Core migration.
- AutoMapper mapping profile.
- Standardized API responses.
- Swagger endpoint documentation.

Not included:

- Shop owner module.
- Business verification.
- Admin dashboard.
- Job posting.
- Job search.
- Applications.
- Notifications.
- Detailed weekday/time-slot availability.

## Endpoints

Student-only:

- `POST /api/student/profile`
- `GET /api/student/profile`
- `PUT /api/student/profile`
- `DELETE /api/student/profile`

Admin read-only:

- `GET /api/student/profile/{profileId}`

## Security

`RightToWorkShareCode` is accepted on create/update, protected before storage, and intentionally excluded from `StudentProfileResponseDto`.

Shop owners are not authorized for these APIs.

## Migration

Migration added:

- `AddStudentProfileModule`
- `FilterActiveStudentProfileUserIndex`
- `RedesignStudentProfileAvailability`

Tables added:

- `StudentProfiles`

Tables removed:

- `StudentAvailabilities`
