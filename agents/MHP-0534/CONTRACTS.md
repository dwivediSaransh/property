# Contract for MHP-0534

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `searchListings` (query)
- Variables / input: `areaId,query,propertyType,minPrice,maxPrice,minArea,maxArea,areaUnit,sort,pageSize,cursor`
- Response root: `data.searchListings`
- Backend: `ListingQuery.Search`
- Role / entitlement: `public`
- CTA: `View property` → `navigateToDetail` (navigation)
- URL: `/properties`; mobile route `RESULTSScreen`
- Wireframes: `design/wireframes/desktop/RESULTS.svg` and `design/wireframes/mobile/RESULTS.svg`

## UI element binding checklist

- `RESULTS-C01` Location search → `search.localityQuery` (QUERY_VARIABLE); `searchListings`; public
- `RESULTS-C02` Filter sidebar → `view.filterPanelOpen` (LOCAL_STATE); `searchListings`; public
- `RESULTS-C03` Sort → `filters.sort` (LOCAL_STATE); `searchListings`; public
- `RESULTS-C04` Map/list toggle → `view.displayMode` (LOCAL_STATE); `searchListings`; public
- `RESULTS-F01` Location or survey number → `search.locationOrSurvey` (QUERY_VARIABLE); `searchListings`; public
- `RESULTS-F02` Property type → `filters.propertyType` (QUERY_VARIABLE); `searchListings`; public
- `RESULTS-F03` Price range → `filters.price` (QUERY_VARIABLE); `searchListings`; public
- `RESULTS-F04` Area range → `filters.area` (QUERY_VARIABLE); `searchListings`; public
- `RESULTS-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `navigateToDetail`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
