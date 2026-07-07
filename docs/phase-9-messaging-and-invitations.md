# Phase 9 Messaging and Job Invitations

Implemented only Messaging and Job Invitations.

## Scope

Added:

- Message entity.
- General message support.
- Job invitation support.
- Student invitation accept/decline.
- Inbox and conversation APIs.
- Message read status.

Not added:

- Notifications.
- Admin dashboard.

## Endpoints

Student and ShopOwner:

- `POST /api/messages/send`
- `GET /api/messages/inbox`
- `GET /api/messages/conversation/{userId}`
- `PUT /api/messages/{id}/read`

Student-only:

- `PUT /api/messages/{id}/invitation-status`

## Business Rules

- Verified shop owners can message available students.
- Verified shop owners can send job invitations to available students.
- Job invitations require a published active job posting owned by the shop owner.
- Students can reply only inside an existing conversation.
- Students can accept or decline invitations sent to them.
- Students must have `ConsentToShareProfile = true`.
- Students must have `IsAvailableForWork = true`.
- Users can only view conversations they participate in.
- Responses do not expose sensitive profile data such as right-to-work share codes, phone numbers, dates of birth, shop addresses, or licence numbers.

## Migration

Applied migration:

- `AddMessagingAndInvitationsModule`

Table added:

- `Messages`
