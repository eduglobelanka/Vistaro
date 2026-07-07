# Vistro Backend

Vistro is a UK-focused job-finding backend for students, job seekers, shop owners, and admins.

## Phase Status

Phase 1 set up the backend solution and clean architecture project boundaries.
Phase 2 added authentication only.
Phase 3 added the Student / Job Seeker profile module only.
Phase 4 added the Shop Owner / Employer profile module only.
Phase 5 added the Job Posting module only.
Phase 6 added Student Job Search only.
Phase 7 added Student Job Applications only.
Phase 8 added Employer Search for Available Students only.
Phase 9 added Messaging and Job Invitations only.
Phase 10 added Admin Dashboard and Management APIs only.
Final phase completed the remaining MVP modules: conversation-backed messaging, job invitations, notifications, audit logging, admin extensions, rate limiting, Swagger authentication documentation, and final review documentation.

Implemented:

- `Vistro.Api` for ASP.NET Core Web API entry points.
- `Vistro.Application` for use cases, DTOs, validation contracts, and service abstractions.
- `Vistro.Domain` for business entities, enums, value objects, and domain rules.
- `Vistro.Infrastructure` for persistence, external services, file storage, and identity integrations.
- Baseline `/health` endpoint.
- ASP.NET Core Identity user storage.
- JWT access tokens.
- Refresh tokens.
- Role management for `Admin`, `Student`, and `ShopOwner`.
- Student profile APIs.
- Shop owner profile APIs.
- Business document upload APIs.
- ShopOwner-only job posting APIs.
- Student-only published job search API.
- Student job application APIs.
- Approved-ShopOwner available student search API.
- Messaging and job invitation APIs.
- Admin dashboard and management APIs.
- Conversation-backed final messaging APIs.
- Notification read APIs and event notification persistence.
- Audit log persistence and admin audit-log listing.
- Global API rate limiting.
- FluentValidation validation rules.
- AutoMapper profile mapping.
- Swagger endpoint documentation.

Future production improvements:

- Real email provider and branded email templates.
- Distance-based postcode search.
- Dedicated automated test project.
- Production file scanning and cloud object storage.

## SDK Requirement

Projects target `net10.0`. Install the .NET 10 SDK before running restore/build locally.
