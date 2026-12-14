# Contract for MHP-0533

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `featuredListings` (query)
- Variables / input: `areaId,propertyType,pageSize`
- Response root: `data.featuredListings`
- Backend: `ListingQuery.Featured`
- Role / entitlement: `public`
- CTA: `Explore properties` → `navigateToResults` (navigation)
- URL: `/`; mobile route `HOMEScreen`
- Wireframes: `design/wireframes/desktop/HOME.svg` and `design/wireframes/mobile/HOME.svg`

## UI element binding checklist

- `HOME-C01` Location search → `search.localityQuery` (QUERY_VARIABLE); `featuredListings`; public
- `HOME-C02` Buy / Sell tabs → `view.intent` (LOCAL_STATE); `featuredListings`; public
- `HOME-C03` Property type → `filters.propertyType` (QUERY_VARIABLE); `featuredListings`; public
- `HOME-C04` Recently listed → `featured.items` (SERVER_DERIVED); `featuredListings`; public
- `HOME-F01` Location / society / landmark → `search.query` (QUERY_VARIABLE); `featuredListings`; public
- `HOME-F02` Property type → `filters.propertyType` (QUERY_VARIABLE); `featuredListings`; public
- `HOME-F03` Budget range → `filters.budget` (QUERY_VARIABLE); `featuredListings`; public
- `HOME-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `navigateToResults`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
