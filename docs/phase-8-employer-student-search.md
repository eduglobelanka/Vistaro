# Phase 8 Employer Student Search

Implemented only Employer Search for Available Students.

## Scope

Added:

- ShopOwner-only available student search endpoint.
- Approved shop owner enforcement.
- Search request DTO.
- `AvailableStudentSearchResultDto`.
- Paginated search response DTO.
- Search validation.
- Available student query with filtering, pagination, and sorting.

Not added:

- Messaging.
- Employer student outreach.
- Admin access.

## Endpoint

Approved ShopOwner-only:

- `GET /api/employer/students/search`

## Filters

- `city`
- `postcode`
- `preferredJobCategory`
- `employmentPreference`
- `maxHoursPerWeek`
- `preferredSearchRadius`
- `visaType`
- `pageNumber`
- `pageSize`
- `sortBy`

Allowed `sortBy` values:

- `newest`
- `hoursHighToLow`
- `hoursLowToHigh`
- `rateLowToHigh`
- `rateHighToLow`

## Business Rules

- Only approved shop owners can access the endpoint.
- Students cannot access the endpoint.
- Admin access is not implemented in this phase.
- Returned students must have `ConsentToShareProfile = true`.
- Returned students must have `IsAvailableForWork = true`.
- The response does not expose sensitive student data such as right-to-work share code, email, phone number, date of birth, or consent internals.

## Migration

No EF Core migration was required for Phase 8 because this phase only adds query/API behavior over existing student profile fields.
