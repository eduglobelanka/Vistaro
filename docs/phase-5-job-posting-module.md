# Phase 5 Job Posting Module

Implemented only the Job Posting module.

## Scope

Added:

- Job posting entity.
- Job posting DTOs, validators, repository, service, and mapping.
- ShopOwner-only job posting endpoints.
- Ownership checks for every job posting read/write endpoint.
- Verified shop owner enforcement for creating and publishing job postings.

Not added:

- Student job search.
- Job applications.
- Messaging.
- Admin management or approval endpoints.

## Endpoints

ShopOwner-only:

- `POST /api/job-postings`
- `GET /api/job-postings/my`
- `GET /api/job-postings/{id}`
- `PUT /api/job-postings/{id}`
- `DELETE /api/job-postings/{id}`

## Business Rules

- Students cannot create job postings.
- Shop owners can only manage their own job postings.
- Only approved shop owner profiles can create job postings.
- Only approved shop owner profiles can publish job postings.
- Deleting a job posting is a soft delete.
- Phase 5 does not expose public job browsing.

## Migration

Applied migration:

- `AddJobPostingModule`

Table added:

- `JobPostings`
