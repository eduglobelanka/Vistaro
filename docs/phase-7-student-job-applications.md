# Phase 7 Student Job Applications

Implemented only the Student Job Application module.

## Scope

Added:

- Job application entity.
- Job application DTOs, validators, repository, service, and mapping.
- Student application submission.
- Student application withdrawal.
- Student view of own applications.
- Shop owner view of applications for their own job posts.
- Shop owner status updates for applications on their own job posts.

Not added:

- Messaging.
- Employer student search.
- Public application browsing.

## Endpoints

Student-only:

- `POST /api/job-applications/{jobPostingId}/apply`
- `GET /api/job-applications/my`
- `PUT /api/job-applications/{id}/withdraw`

ShopOwner-only:

- `GET /api/job-applications/employer`
- `PUT /api/job-applications/{id}/status`

## Business Rules

- Students can apply only to published active jobs.
- Students must have an active completed profile before applying.
- A student cannot apply to the same job twice.
- New applications start with `Pending` status.
- Students can only withdraw their own applications.
- Withdrawn applications remain active records with `Withdrawn` status, so the application history remains visible and duplicate applications stay blocked.
- Shop owners can view and update applications only for their own job posts.
- Shop owners cannot update withdrawn applications.

## Migration

Applied migration:

- `AddJobApplicationModule`

Table added:

- `JobApplications`

The `JobApplications` foreign keys use `NoAction` delete behavior to avoid SQL Server multiple cascade paths. This matches the existing soft-delete approach for profiles and job postings.
