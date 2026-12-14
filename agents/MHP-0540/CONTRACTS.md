# Contract for MHP-0540

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `searchListings` (query)
- Variables / input: `filters,cursor`
- Response root: `data.searchListings`
- Backend: `ListingQuery.Search`
- Role / entitlement: `public`
- CTA: `Modify filters` → `createBuyerInterest` (mutation)
- URL: `/properties?empty=1`; mobile route `RESULTS_EMPTYScreen`
- Wireframes: `design/wireframes/desktop/RESULTS_EMPTY.svg` and `design/wireframes/mobile/RESULTS_EMPTY.svg`

## UI element binding checklist

- `RESULTS_EMPTY-C01` Empty-state illustration → `results.empty` (SERVER_DERIVED); `searchListings`; public
- `RESULTS_EMPTY-C02` Broaden radius → `filters.radius` (QUERY_VARIABLE); `searchListings`; public
- `RESULTS_EMPTY-C03` Register interest → `interest.create` (SERVER_DERIVED); `searchListings`; public
- `RESULTS_EMPTY-F01` Location → `filters.localityId` (QUERY_VARIABLE); `searchListings`; public
- `RESULTS_EMPTY-F02` Filter review → `filters.active` (QUERY_VARIABLE); `searchListings`; public
- `RESULTS_EMPTY-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `createBuyerInterest`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
