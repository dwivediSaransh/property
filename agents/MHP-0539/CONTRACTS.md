# Contract for MHP-0539

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `searchFacetOptions` (query)
- Variables / input: `areaId,propertyType`
- Response root: `data.searchFacetOptions`
- Backend: `ListingQuery.Facets`
- Role / entitlement: `public`
- CTA: `Apply filters` → `applyFilters` (local)
- URL: `/properties/filters`; mobile route `FILTERSScreen`
- Wireframes: `design/wireframes/desktop/FILTERS.svg` and `design/wireframes/mobile/FILTERS.svg`

## UI element binding checklist

- `FILTERS-C01` Filter sections → `filters.sections` (QUERY_VARIABLE); `searchFacetOptions`; public
- `FILTERS-C02` Price range → `filters.price` (QUERY_VARIABLE); `searchFacetOptions`; public
- `FILTERS-C03` Area units → `filters.areaUnit` (LOCAL_STATE); `searchFacetOptions`; public
- `FILTERS-C04` Clear all → `filters.clear` (LOCAL_STATE); `searchFacetOptions`; public
- `FILTERS-F01` Property type → `filters.propertyType` (QUERY_VARIABLE); `searchFacetOptions`; public
- `FILTERS-F02` Location radius → `filters.radius` (QUERY_VARIABLE); `searchFacetOptions`; public
- `FILTERS-F03` Price min / max → `filters.price` (QUERY_VARIABLE); `searchFacetOptions`; public
- `FILTERS-F04` Area min / max → `filters.area` (QUERY_VARIABLE); `searchFacetOptions`; public
- `FILTERS-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `applyFilters`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
