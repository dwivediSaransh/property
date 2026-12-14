# Contract for MHP-0548

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `submitListingForReview` (mutation)
- Variables / input: `listingId,version,acknowledgements`
- Response root: `data.submitListingForReview`
- Backend: `ListingMutation.SubmitForReview`
- Role / entitlement: `seller`
- CTA: `Submit for review` → `submitListingForReview` (mutation)
- URL: `/sell/new/review`; mobile route `SELLREVIEWScreen`
- Wireframes: `design/wireframes/desktop/SELLREVIEW.svg` and `design/wireframes/mobile/SELLREVIEW.svg`

## UI element binding checklist

- `SELLREVIEW-C01` Listing preview → `listing.preview` (MUTATION_INPUT); `submitListingForReview`; seller
- `SELLREVIEW-C02` Consents → `listing.consents` (MUTATION_INPUT); `submitListingForReview`; seller
- `SELLREVIEW-C03` Edit step → `wizard.editStep` (NAVIGATION); `submitListingForReview`; seller
- `SELLREVIEW-C04` Submit → `listing.submit` (MUTATION_INPUT); `submitListingForReview`; seller
- `SELLREVIEW-F01` Contact permission → `listing.contactConsent` (MUTATION_INPUT); `submitListingForReview`; seller
- `SELLREVIEW-F02` Accuracy acknowledgement → `listing.accuracyAcknowledged` (MUTATION_INPUT); `submitListingForReview`; seller
- `SELLREVIEW-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `submitListingForReview`; seller


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
