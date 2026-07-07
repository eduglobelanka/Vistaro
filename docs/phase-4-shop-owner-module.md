# Phase 4 Shop Owner Module

Implemented only the Shop Owner / Employer profile module.

## Scope

Added:

- Shop owner profile entity and APIs.
- Business document metadata entity and APIs.
- Secure local document storage abstraction.
- Upload validation for business documents.
- ShopOwner-only authorization on all shop owner endpoints.

Not added:

- Work type selection.
- Job posting.
- Profile approval workflow endpoints.
- Admin verification actions.
- Messaging, search, or applications.
- Public document download endpoint.

## Endpoints

ShopOwner-only:

- `POST /api/shop-owner/profile`
- `GET /api/shop-owner/profile`
- `PUT /api/shop-owner/profile`
- `DELETE /api/shop-owner/profile`
- `POST /api/shop-owner/business-documents`
- `GET /api/shop-owner/business-documents`
- `DELETE /api/shop-owner/business-documents/{id}`

## Business Rules

- Each active shop owner user can have one active shop owner profile.
- New profiles start with `BusinessVerificationStatus.Pending`.
- Updating a profile does not approve or reject it.
- Deleting a profile is a soft delete.
- Business documents start with `DocumentVerificationStatus.Pending`.
- Deleting a business document is a soft delete.
- API responses do not expose the physical stored file path.

## Upload Rules

Allowed document types:

- `.pdf`
- `.jpg`
- `.jpeg`
- `.png`

Maximum file size: 5 MB.

Stored files are written under the configured `FileStorage:BusinessDocumentsPath`. If the setting is missing, the API uses a local `storage/business-documents` folder under the running application base directory.

## Migration

Applied migration:

- `AddShopOwnerProfileModule`

Tables added:

- `ShopOwnerProfiles`
- `BusinessDocuments`
