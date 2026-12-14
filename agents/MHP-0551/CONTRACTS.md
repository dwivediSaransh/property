# Contract for MHP-0551

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `saveFlatDetails` (mutation)
- Variables / input: `listingId,version,flatInput`
- Response root: `data.saveFlatDetails`
- Backend: `ListingMutation.SaveFlat`
- Role / entitlement: `seller`
- CTA: `Continue` → `saveFlatDetails` (mutation)
- URL: `/sell/new/flat`; mobile route `SELLFLATScreen`
- Wireframes: `design/wireframes/desktop/SELLFLAT.svg` and `design/wireframes/mobile/SELLFLAT.svg`

## UI element binding checklist

- `SELLFLAT-C01` Society picker → `listing.societyId` (MUTATION_INPUT); `saveFlatDetails`; seller
- `SELLFLAT-C02` BHK selector → `filters.bhk` (MUTATION_INPUT); `saveFlatDetails`; seller
- `SELLFLAT-C03` Area unit → `filters.areaUnit` (LOCAL_STATE); `saveFlatDetails`; seller
- `SELLFLAT-C04` Optional amenities → `listing.amenities` (MUTATION_INPUT); `saveFlatDetails`; seller
- `SELLFLAT-F01` Society / building → `listing.societyId` (MUTATION_INPUT); `saveFlatDetails`; seller
- `SELLFLAT-F02` Configuration → `listing.bhk` (MUTATION_INPUT); `saveFlatDetails`; seller
- `SELLFLAT-F03` Carpet area → `filters.carpetArea` (MUTATION_INPUT); `saveFlatDetails`; seller
- `SELLFLAT-F04` Floor → `listing.floor` (MUTATION_INPUT); `saveFlatDetails`; seller
- `SELLFLAT-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `saveFlatDetails`; seller


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
