# Contract for MHP-0535

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `listingsInViewport` (query)
- Variables / input: `north,south,east,west,filters,limit`
- Response root: `data.listingsInViewport`
- Backend: `ListingQuery.InViewport`
- Role / entitlement: `public`
- CTA: `Open listing` → `navigateToDetail` (navigation)
- URL: `/map`; mobile route `MAPScreen`
- Wireframes: `design/wireframes/desktop/MAP.svg` and `design/wireframes/mobile/MAP.svg`

## UI element binding checklist

- `MAP-C01` Map canvas → `map.viewport` (QUERY_OUTPUT); `listingsInViewport`; public
- `MAP-C02` Price markers → `result.items[].askingPrice` (QUERY_OUTPUT); `listingsInViewport`; public
- `MAP-C03` Legend → `map.legend` (QUERY_OUTPUT); `listingsInViewport`; public
- `MAP-C04` Result rail → `result.items` (SERVER_DERIVED); `listingsInViewport`; public
- `MAP-F01` Locality → `filters.localityId` (SERVER_DERIVED); `listingsInViewport`; public
- `MAP-F02` Radius → `filters.radius` (QUERY_VARIABLE); `listingsInViewport`; public
- `MAP-F03` Property type → `filters.propertyType` (QUERY_VARIABLE); `listingsInViewport`; public
- `MAP-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `navigateToDetail`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
