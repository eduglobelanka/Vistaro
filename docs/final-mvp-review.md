# Vistro Final MVP Review

## 1. Folder Structure

- `src/Vistro.Api` - controllers, API startup, middleware registration, Swagger, health check.
- `src/Vistro.Application` - DTOs, validators, interfaces, mapping profiles, application services.
- `src/Vistro.Domain` - entities, enums, shared domain models.
- `src/Vistro.Infrastructure` - EF Core persistence, repositories, Identity, JWT, file storage, notifications, audit logs.
- `src/Vistro.Infrastructure/Persistence/Migrations` - EF Core migration history.
- `docs` - phase notes and final MVP review.

## 2. Database Diagram

```text
AspNetUsers
  |-- RefreshTokens
  |-- StudentProfiles
  |     |-- JobApplications
  |     |-- Conversations
  |-- ShopOwnerProfiles
        |-- BusinessDocuments
        |-- JobPostings
        |     |-- JobApplications
        |     |-- Messages
        |     |-- JobInvitations
        |-- Conversations

Conversations
  |-- Messages
  |-- JobInvitations

AspNetUsers
  |-- Notifications
  |-- AuditLogs
```

## 3. List of Tables

- `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, `AspNetUserTokens`
- `RefreshTokens`
- `StudentProfiles`
- `ShopOwnerProfiles`
- `BusinessDocuments`
- `JobPostings`
- `JobApplications`
- `Messages`
- `Conversations`
- `JobInvitations`
- `Notifications`
- `AuditLogs`
- `__EFMigrationsHistory`

## 4. Entity Relationships

- One user can own one active student profile.
- One user can own one active shop owner profile.
- A shop owner profile owns many business documents and job postings.
- A job posting belongs to one shop owner profile.
- A student profile can submit many job applications.
- A job application links one student profile to one job posting.
- A conversation links one student profile and one shop owner profile.
- A conversation contains many messages.
- A job invitation links one conversation to one job posting.
- Notifications belong to users.
- Audit logs store action history by user id and entity reference.

## 5. API Endpoint List

### Authentication and Roles

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/refresh-token`
- `POST /api/auth/revoke-refresh-token`
- `GET /api/auth/me`
- `GET /api/roles`
- `POST /api/roles`
- `POST /api/roles/assign`
- `POST /api/roles/remove`

### Student

- `POST /api/student/profile`
- `GET /api/student/profile`
- `GET /api/student/profile/{profileId}`
- `PUT /api/student/profile`
- `DELETE /api/student/profile`
- `GET /api/jobs/search`
- `POST /api/job-applications/{jobPostingId}/apply`
- `GET /api/job-applications/my`
- `PUT /api/job-applications/{id}/withdraw`

### Shop Owner

- `POST /api/shop-owner/profile`
- `GET /api/shop-owner/profile`
- `PUT /api/shop-owner/profile`
- `DELETE /api/shop-owner/profile`
- `POST /api/shop-owner/business-documents`
- `GET /api/shop-owner/business-documents`
- `DELETE /api/shop-owner/business-documents/{id}`
- `POST /api/job-postings`
- `GET /api/job-postings/my`
- `GET /api/job-postings/{id}`
- `PUT /api/job-postings/{id}`
- `DELETE /api/job-postings/{id}`
- `GET /api/employer/students/search`
- `GET /api/job-applications/employer`
- `PUT /api/job-applications/{id}/status`

### Messaging, Invitations, Notifications

- `POST /api/messages/send`
- `GET /api/messages/inbox`
- `GET /api/messages/conversation/{conversationId}`
- `GET /api/messages/conversation/by-user/{userId}`
- `PUT /api/messages/{id}/read`
- `PUT /api/messages/read/{messageId}`
- `PUT /api/messages/{id}/invitation-status`
- `POST /api/job-invitations/send`
- `PUT /api/job-invitations/{id}/accept`
- `PUT /api/job-invitations/{id}/decline`
- `GET /api/notifications`
- `PUT /api/notifications/{id}/read`

### Admin

- `GET /api/admin/dashboard/stats`
- `GET /api/admin/users`
- `GET /api/admin/users/{id}`
- `PUT /api/admin/users/{id}/activate`
- `PUT /api/admin/users/{id}/deactivate`
- `DELETE /api/admin/users/{id}`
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
- `DELETE /api/admin/job-postings/{id}`
- `GET /api/admin/job-applications`
- `GET /api/admin/messages`
- `GET /api/admin/audit-logs`

## 6. Role Permissions Matrix

| Feature | Admin | Student | ShopOwner |
| --- | --- | --- | --- |
| Register and login | Yes | Yes | Yes |
| Manage roles | Yes | No | No |
| Manage student profile | Read via admin API | Own profile | No |
| Search jobs | No | Yes | No |
| Apply to jobs | No | Yes | No |
| Withdraw applications | No | Yes | No |
| Manage shop profile | Read/approve/reject | No | Own profile |
| Upload business documents | Review | No | Own documents |
| Create and manage job postings | Moderate | No | Own jobs, verified only |
| Search available students | No | No | Verified only |
| Send employer message | No | No | Verified only |
| Reply to messages | No | Existing conversations | Yes |
| Send job invitations | No | No | Verified only |
| Accept or decline invitations | No | Yes | No |
| Read notifications | Own | Own | Own |
| Admin dashboard, users, audit logs | Yes | No | No |

## 7. Swagger Summary

- Swagger is enabled in development.
- JWT bearer authentication is documented through the Swagger security definition.
- Controllers expose route metadata through attributes.
- API responses are wrapped with the project `ApiResponse<T>` contract.
- The `/health` endpoint remains available for runtime checks.

## 8. Remaining Future Features

- Real email provider and branded email templates.
- Distance-based search using geocoding or postcode coordinates.
- Full integration or API tests in a dedicated test project.
- Admin UI frontend.
- File virus scanning and cloud object storage.
- Background jobs for expired postings and notification dispatch.

## 9. Production Deployment Checklist

- Set production SQL Server connection string in secure configuration.
- Set strong JWT issuer, audience, signing key, and token lifetime values.
- Configure HTTPS, HSTS, CORS policy, and reverse proxy headers.
- Run `dotnet ef database update` against the target database.
- Seed only required roles and admin user.
- Configure persistent file storage for business documents.
- Add structured logging and centralized log collection.
- Configure health checks for API and database.
- Enable backups, retention, and restore testing for SQL Server.
- Disable development Swagger exposure if public access is not intended.

## 10. Security Checklist

- ASP.NET Core Identity handles user and password storage.
- JWT access tokens and refresh tokens are implemented.
- Role-based authorization protects student, shop owner, and admin APIs.
- Verified-shop-owner checks protect job posting, student search, messaging, and invitations.
- Duplicate applications, conversations, and pending invitations are blocked.
- File upload size, extension, and content type validation are applied.
- Global rate limiting is configured.
- Sensitive student profile fields use the project sensitive-data protector.
- Audit logging records key authentication, job, application, invitation, and admin events.

## 11. Performance Checklist

- Search endpoints use pagination.
- Read-heavy admin and search queries use `AsNoTracking()` where appropriate.
- EF indexes exist for identity, profile ownership, active records, conversations, invitations, notifications, and audit logs.
- Projection is used for admin list responses.
- Related entities are loaded intentionally for DTO mapping and authorization checks.
- Global rate limiting reduces abusive request volume.

## 12. Final Project Review Score

Score: 8/10.

The MVP backend is complete enough for local validation: authentication, profiles, business verification, jobs, search, applications, messaging, invitations, admin management, notifications, audit logging, Swagger, health checks, rate limiting, and EF migrations are present and build successfully.

The main remaining production gaps are external email delivery, dedicated automated test coverage, distance search, and hardened production operations around uploads, monitoring, and deployment automation.
