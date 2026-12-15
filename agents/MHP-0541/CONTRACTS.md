# Contract for MHP-0541

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `compareListings` (query)
- Variables / input: `listingIds,areaBasis`
- Response root: `data.compareListings`
- Backend: `ListingQuery.Compare`
- Role / entitlement: `public`
- CTA: `View evidence` → `navigateToDetail` (navigation)
- URL: `/compare`; mobile route `COMPAREScreen`
- Wireframes: `design/wireframes/desktop/COMPARE.svg` and `design/wireframes/mobile/COMPARE.svg`

## UI element binding checklist

- `COMPARE-C01` Compare cards → `comparisons.items[]` (QUERY_OUTPUT); `compareListings`; public
- `COMPARE-C02` Property selection → `compare.listingIds` (QUERY_VARIABLE); `compareListings`; public
- `COMPARE-C03` Price basis → `compare.areaBasis` (QUERY_VARIABLE); `compareListings`; public
- `COMPARE-C04` Share → `compare.share` (NAVIGATION); `compareListings`; public
- `COMPARE-F01` Selected properties → `compare.listingIds` (SERVER_DERIVED); `compareListings`; public
- `COMPARE-F02` Area unit → `filters.areaUnit` (LOCAL_STATE); `compareListings`; public
- `COMPARE-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `navigateToDetail`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
