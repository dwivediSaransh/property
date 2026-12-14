# Contract for MHP-0552

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `saveLandDetails` (mutation)
- Variables / input: `listingId,version,landInput`
- Response root: `data.saveLandDetails`
- Backend: `ListingMutation.SaveLand`
- Role / entitlement: `seller`
- CTA: `Continue` → `saveLandDetails` (mutation)
- URL: `/sell/new/land`; mobile route `SELLLANDScreen`
- Wireframes: `design/wireframes/desktop/SELLLAND.svg` and `design/wireframes/mobile/SELLLAND.svg`

## UI element binding checklist

- `SELLLAND-C01` Survey input → `listing.surveyIdentifier` (MUTATION_INPUT); `saveLandDetails`; seller
- `SELLLAND-C02` Land-use selector → `listing.landUse` (MUTATION_INPUT); `saveLandDetails`; seller
- `SELLLAND-C03` Area unit → `filters.areaUnit` (LOCAL_STATE); `saveLandDetails`; seller
- `SELLLAND-C04` Map pin → `listing.geoPin` (MUTATION_INPUT); `saveLandDetails`; seller
- `SELLLAND-F01` District / taluka / village → `listing.locationIds` (MUTATION_INPUT); `saveLandDetails`; seller
- `SELLLAND-F02` Survey / Gat / CTS → `parcel.surveyIdentifier` (MUTATION_INPUT); `saveLandDetails`; seller
- `SELLLAND-F03` Approximate area → `listing.area` (MUTATION_INPUT); `saveLandDetails`; seller
- `SELLLAND-F04` Land use → `filters.landUse` (MUTATION_INPUT); `saveLandDetails`; seller
- `SELLLAND-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `saveLandDetails`; seller


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
