# Contract for MHP-0553

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `listingReviewStatus` (query)
- Variables / input: `listingId`
- Response root: `data.listingReviewStatus`
- Backend: `ListingQuery.ReviewStatus`
- Role / entitlement: `seller`
- CTA: `View listing` → `requestListingCorrection` (mutation)
- URL: `/seller/listing/:id/status`; mobile route `SELLSTATUSScreen`
- Wireframes: `design/wireframes/desktop/SELLSTATUS.svg` and `design/wireframes/mobile/SELLSTATUS.svg`

## UI element binding checklist

- `SELLSTATUS-C01` Timeline → `review.events[]` (QUERY_OUTPUT); `listingReviewStatus`; seller
- `SELLSTATUS-C02` Reviewer notes → `review.publicNotes` (QUERY_OUTPUT); `listingReviewStatus`; seller
- `SELLSTATUS-C03` Update request → `review.correctionRequested` (QUERY_OUTPUT); `listingReviewStatus`; seller
- `SELLSTATUS-C04` Contact consent → `listing.contactConsent` (QUERY_VARIABLE); `listingReviewStatus`; seller
- `SELLSTATUS-F01` Listing ID → `listing.id` (SERVER_DERIVED); `listingReviewStatus`; seller
- `SELLSTATUS-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `requestListingCorrection`; seller


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
