# Contract for MHP-0547

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `requestOptionalPhotoUpload` (mutation)
- Variables / input: `listingId,contentType,fileSize,caption`
- Response root: `data.requestOptionalPhotoUpload`
- Backend: `MediaMutation.UploadTicket`
- Role / entitlement: `seller`
- CTA: `Continue to review` → `skipOptionalPhotos` (local)
- URL: `/sell/new/photos`; mobile route `SELLMEDIAScreen`
- Wireframes: `design/wireframes/desktop/SELLMEDIA.svg` and `design/wireframes/mobile/SELLMEDIA.svg`

## UI element binding checklist

- `SELLMEDIA-C01` Optional photo upload → `listing.optionalMedia` (OPTIONAL_UPLOAD); `requestOptionalPhotoUpload`; seller
- `SELLMEDIA-C02` Preview → `listing.mediaPreview` (NAVIGATION); `requestOptionalPhotoUpload`; seller
- `SELLMEDIA-C03` Remove → `saved.removeId` (MUTATION_INPUT); `requestOptionalPhotoUpload`; seller
- `SELLMEDIA-C04` Skip → `wizard.skipPhotos` (MUTATION_INPUT); `requestOptionalPhotoUpload`; seller
- `SELLMEDIA-F01` Photo caption (optional) → `listing.photoCaption` (MUTATION_INPUT); `requestOptionalPhotoUpload`; seller
- `SELLMEDIA-F02` Feature notes (optional) → `listing.featureNotes` (MUTATION_INPUT); `requestOptionalPhotoUpload`; seller
- `SELLMEDIA-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `skipOptionalPhotos`; seller


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
