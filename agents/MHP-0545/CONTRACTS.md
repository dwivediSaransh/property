# Contract for MHP-0545

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `saveListingDraft` (mutation)
- Variables / input: `id,input,idempotencyKey`
- Response root: `data.saveListingDraft`
- Backend: `ListingMutation.SaveDraft`
- Role / entitlement: `seller`
- CTA: `Save and continue` → `saveListingDraft` (mutation)
- URL: `/sell/new/basics`; mobile route `SELLBASICScreen`
- Wireframes: `design/wireframes/desktop/SELLBASIC.svg` and `design/wireframes/mobile/SELLBASIC.svg`

## UI element binding checklist

- `SELLBASIC-C01` Wizard stepper → `listing.step` (MUTATION_INPUT); `saveListingDraft`; seller
- `SELLBASIC-C02` Input controls → `listing.fields` (MUTATION_INPUT); `saveListingDraft`; seller
- `SELLBASIC-C03` Back → `wizard.previous` (NAVIGATION); `saveListingDraft`; seller
- `SELLBASIC-C04` Save draft → `listing.saveDraft` (MUTATION_INPUT); `saveListingDraft`; seller
- `SELLBASIC-F01` Property category → `draft.propertyType` (MUTATION_INPUT); `saveListingDraft`; seller
- `SELLBASIC-F02` District / taluka → `listing.locationIds` (MUTATION_INPUT); `saveListingDraft`; seller
- `SELLBASIC-F03` Locality → `filters.localityId` (MUTATION_INPUT); `saveListingDraft`; seller
- `SELLBASIC-F04` Approximate area → `listing.area` (MUTATION_INPUT); `saveListingDraft`; seller
- `SELLBASIC-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `saveListingDraft`; seller


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
