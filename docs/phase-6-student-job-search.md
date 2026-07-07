# Phase 6 Student Job Search

Implemented only Student Job Search.

## Scope

Added:

- Student-only job search endpoint.
- Search request DTO.
- `JobSearchResultDto`.
- Paginated search response DTO.
- Search validation.
- Published active job query with filtering, pagination, and sorting.

Not added:

- Job applications.
- Messaging.
- Admin management.
- Public job browsing.

## Endpoint

Student-only:

- `GET /api/jobs/search`

## Filters

- `keyword`
- `jobCategory`
- `employmentType`
- `contractType`
- `city`
- `postcode`
- `minSalary`
- `maxSalary`
- `hoursPerWeek`
- `startDate`
- `pageNumber`
- `pageSize`
- `sortBy`

Allowed `sortBy` values:

- `newest`
- `salaryHighToLow`
- `salaryLowToHigh`

## Business Rules

- Only jobs with `Status = Published` and `IsActive = true` are returned.
- Draft, closed, and soft-deleted jobs are excluded.
- Shop owners still manage only their own job postings through Phase 5 endpoints.
- Search responses do not expose employer-sensitive data such as email, phone number, address, licence number, document data, or file paths.
- Search responses include basic shop display information only: `ShopName`, `BusinessType`, `ShopCity`, and `ShopPostcode`.

## Migration

No EF Core migration was required for Phase 6 because this phase only adds query/API behavior over the existing `JobPostings` and `ShopOwnerProfiles` tables.
